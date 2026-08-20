using System;
using System.Collections;
using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

namespace VoicePaveRunner
{
    public class MicInput : MonoBehaviour
    {
        public enum PitchBand { Low, Mid, High }

        [Header("Device")]
        public string deviceName = "";
        public int sampleWindow = 1024;
        public int recordFrequency = 44100;

        [Header("Detection")]
        [Range(0f, 1f)] public float sustainedThreshold = 0.010f;
        [Range(0f, 1f)] public float shortThreshold = 0.035f;
        public float minSustainDuration = 0.10f;
        public float maxShortDuration = 0.30f;
        public float shortCooldown = 0.35f;
        public float zcrLowMax = 0.05f;
        public float zcrHighMin = 0.12f;
        public float volumeLerp = 8f;

        public float Volume { get; private set; }
        public float LastRawRMS { get; private set; }
        public float PitchZCR { get; private set; }
        public PitchBand CurrentBand { get; private set; }
        public bool IsSustained { get; private set; }

        public event Action<float> OnVolumeEvent;
        public event Action OnBlowStart;
        public event Action OnBlowEnd;
        public event Action<float, PitchBand> OnShortBlow;

        AudioClip micClip;
        float[] samples;
        float sustainedTimer;
        float belowThresholdTimer;
        float lastShortTime = -100f;
        bool shortBlowConsumed;
        bool simulatedHold;
        bool micReady;

        const string PrefKeyPermissionDenied = "MicPermissionDenied";

        // 权限管理状态
        bool isRequestingPermission = false;
        bool isPermissionDenied = false;

        void Awake()
        {
            samples = new float[sampleWindow];
            isPermissionDenied = PlayerPrefs.GetInt(PrefKeyPermissionDenied, 0) == 1;
        }

        void SetPermissionDenied(bool denied)
        {
            isPermissionDenied = denied;
            PlayerPrefs.SetInt(PrefKeyPermissionDenied, denied ? 1 : 0);
            PlayerPrefs.Save();
        }

        void Start()
        {
        }

        void OnDestroy()
        {
            if (!string.IsNullOrEmpty(deviceName) && Microphone.IsRecording(deviceName))
                Microphone.End(deviceName);
        }

        /// <summary>
        /// 检查并请求麦克风权限（仅Android需要运行时权限）
        /// </summary>
        public void CheckAndRequestPermission()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (Permission.HasUserAuthorizedPermission(Permission.Microphone))
            {
                // 已有权限，直接启动麦克风
                Debug.Log("✅ 麦克风权限已存在，正在启动...");
                StartCoroutine(InitMicRoutine());
            }
            else if (!isRequestingPermission && !isPermissionDenied)
            {
                // 没有权限且未在请求中且未被拒绝过 → 发起请求
                Debug.Log("📢 请求麦克风权限...");
                isRequestingPermission = true;
                Permission.RequestUserPermission(Permission.Microphone);
                
                // 启动协程等待用户操作结果
                StartCoroutine(WaitForPermissionResult());
            }
            else if (isPermissionDenied)
            {
                // 用户曾拒绝过，显示提示
                Debug.LogWarning("⚠️ 麦克风权限已被拒绝，请到系统设置中开启");
                // 可选：在这里显示 UI 提示，引导用户去设置
                // UIManager.ShowPermissionDeniedTip();
            }
#elif UNITY_IOS && !UNITY_EDITOR
            // iOS 权限检查
            if (Application.HasUserAuthorization(UserAuthorization.Microphone))
            {
                Debug.Log("✅ 麦克风权限已存在，正在启动...");
                StartCoroutine(InitMicRoutine());
            }
            else if (!isRequestingPermission && !isPermissionDenied)
            {
                Debug.Log("📢 请求麦克风权限...");
                isRequestingPermission = true;
                Application.RequestUserAuthorization(UserAuthorization.Microphone);
                StartCoroutine(WaitForPermissionResult());
            }
            else if (isPermissionDenied)
            {
                Debug.LogWarning("⚠️ 麦克风权限已被拒绝，请到系统设置中开启");
            }
#else
            // 编辑器或PC平台，直接启动
            StartCoroutine(InitMicRoutine());
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        /// <summary>
        /// 等待用户对权限弹窗的操作结果
        /// </summary>
        IEnumerator WaitForPermissionResult()
        {
            // 等待用户操作（最多10秒）
            float timeout = 10f;
            while (timeout > 0f && !micReady)
            {
                if (Permission.HasUserAuthorizedPermission(Permission.Microphone))
                {
                    // 用户授予了权限
                    isRequestingPermission = false;
                    SetPermissionDenied(false);
                    Debug.Log("✅ 用户已授予麦克风权限，正在启动...");
                    StartCoroutine(InitMicRoutine());
                    yield break;
                }
                timeout -= Time.deltaTime;
                yield return null;
            }

            // 超时或用户未授予
            isRequestingPermission = false;
            if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
            {
                // 用户拒绝了（或点击了"不再询问"）
                SetPermissionDenied(true);
                Debug.LogWarning("⚠️ 用户拒绝了麦克风权限");
                // 可选：显示提示UI，引导用户去设置中开启
                // UIManager.ShowPermissionDeniedTip();
            }
        }

#elif UNITY_IOS && !UNITY_EDITOR
        /// <summary>
        /// 等待用户对权限弹窗的操作结果（iOS）
        /// </summary>
        IEnumerator WaitForPermissionResult()
        {
            float timeout = 10f;
            while (timeout > 0f && !micReady)
            {
                if (Application.HasUserAuthorization(UserAuthorization.Microphone))
                {
                    isRequestingPermission = false;
                    SetPermissionDenied(false);
                    Debug.Log("✅ 用户已授予麦克风权限，正在启动...");
                    StartCoroutine(InitMicRoutine());
                    yield break;
                }
                timeout -= Time.deltaTime;
                yield return null;
            }

            isRequestingPermission = false;
            if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
            {
                SetPermissionDenied(true);
                Debug.LogWarning("⚠️ 用户拒绝了麦克风权限");
            }
        }
#endif

        /// <summary>
        /// 当应用从后台返回前台时调用，用于检测用户是否在设置中手动开启了权限
        /// </summary>
        void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus && isPermissionDenied && !micReady)
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                if (Permission.HasUserAuthorizedPermission(Permission.Microphone))
                {
                    SetPermissionDenied(false);
                    Debug.Log("✅ 用户在设置中手动开启了麦克风权限");
                    StartCoroutine(InitMicRoutine());
                }
#elif UNITY_IOS && !UNITY_EDITOR
                if (Application.HasUserAuthorization(UserAuthorization.Microphone))
                {
                    SetPermissionDenied(false);
                    Debug.Log("✅ 用户在设置中手动开启了麦克风权限");
                    StartCoroutine(InitMicRoutine());
                }
#endif
            }
        }

        /// <summary>
        /// 启动麦克风录音。成功返回 true。
        /// </summary>
        bool StartMic()
        {
            if (Microphone.devices.Length == 0)
            {
                Debug.LogWarning("⚠️ 未检测到麦克风设备");
                return false;
            }

            if (string.IsNullOrEmpty(deviceName))
                deviceName = Microphone.devices[0];

            Debug.Log("🎤 正在启动麦克风，设备: " + deviceName);
            micClip = Microphone.Start(deviceName, true, 1, recordFrequency);

            if (micClip == null)
            {
                Debug.LogError("❌ 麦克风启动失败！");
                return false;
            }

            micReady = true;
            Debug.Log("✅ 麦克风启动成功！");
            return true;
        }

        /// <summary>
        /// 初始化麦克风协程（循环等待设备就绪）
        /// </summary>
        IEnumerator InitMicRoutine()
        {
            // 等待麦克风设备就绪（最多等待5秒）
            float waitTime = 0f;
            while (Microphone.devices.Length == 0 && waitTime < 5f)
            {
                yield return new WaitForSeconds(0.5f);
                waitTime += 0.5f;
            }

            if (Microphone.devices.Length == 0)
            {
                Debug.LogError("❌ 未检测到麦克风设备，请检查权限或硬件");
                yield break;
            }

            // 尝试启动麦克风
            if (!StartMic())
            {
                // 如果启动失败，可能是权限问题，尝试重新检查
                if (!HasMicPermission())
                {
                    Debug.Log("🔄 权限可能未授予，重新请求...");
                    isRequestingPermission = false;
                    CheckAndRequestPermission();
                }
            }
        }

        bool HasMicPermission()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            return Permission.HasUserAuthorizedPermission(Permission.Microphone);
#elif UNITY_IOS && !UNITY_EDITOR
            return Application.HasUserAuthorization(UserAuthorization.Microphone);
#else
            return true;
#endif
        }

        void Update()
        {
            // 模拟模式
            if (simulatedHold)
            {
                Volume = 1f;
                PitchZCR = 0.08f;
                CurrentBand = PitchBand.Mid;
                OnVolumeEvent?.Invoke(Volume);
                if (!IsSustained)
                {
                    IsSustained = true;
                    OnBlowStart?.Invoke();
                }
                return;
            }

            // 如果麦克风未就绪，跳过处理
            if (micClip == null || !micReady) return;

            // 确保麦克风正在录制且有足够的数据
            int micPosition = Microphone.GetPosition(deviceName);
            if (micPosition < sampleWindow) return;

            int pos = micPosition - sampleWindow;
            if (pos < 0) return;
            micClip.GetData(samples, pos);

            LastRawRMS = CalculateRMS(samples);
            Volume = Mathf.Lerp(Volume, LastRawRMS, Time.deltaTime * volumeLerp);
            PitchZCR = CalculateZCR(samples);
            CurrentBand = BandFromZCR(PitchZCR);

            OnVolumeEvent?.Invoke(Volume);
            ProcessSustained();
            ProcessShort();
        }

        float CalculateRMS(float[] data)
        {
            float sum = 0f;
            for (int i = 0; i < data.Length; i++)
                sum += data[i] * data[i];
            return Mathf.Sqrt(sum / data.Length);
        }

        float CalculateZCR(float[] data)
        {
            int zc = 0;
            for (int i = 1; i < data.Length; i++)
                if ((data[i] >= 0 && data[i - 1] < 0) || (data[i] < 0 && data[i - 1] >= 0))
                    zc++;
            return (float)zc / data.Length;
        }

        PitchBand BandFromZCR(float zcr)
        {
            if (zcr <= zcrLowMax) return PitchBand.Low;
            if (zcr >= zcrHighMin) return PitchBand.High;
            return PitchBand.Mid;
        }

        void ProcessSustained()
        {
            if (Volume >= sustainedThreshold)
            {
                belowThresholdTimer = 0f;
                sustainedTimer += Time.deltaTime;
                if (sustainedTimer >= minSustainDuration && !IsSustained)
                {
                    IsSustained = true;
                    OnBlowStart?.Invoke();
                }
            }
            else
            {
                sustainedTimer = 0f;
                belowThresholdTimer += Time.deltaTime;
                if (belowThresholdTimer >= 0.1f && IsSustained)
                {
                    IsSustained = false;
                    OnBlowEnd?.Invoke();
                }
            }
        }

        void ProcessShort()
        {
            if (IsSustained) return;
            if (sustainedTimer > maxShortDuration) return;
            if (Volume < shortThreshold) return;
            if (Time.time - lastShortTime < shortCooldown) return;

            lastShortTime = Time.time;
            shortBlowConsumed = false;
            OnShortBlow?.Invoke(LastRawRMS, CurrentBand);
        }

        public bool IsShortBlowConsumed => shortBlowConsumed;
        public void ConsumeShortBlow() => shortBlowConsumed = true;

        public void SimulateHold(bool active)
        {
            simulatedHold = active;
            if (active)
            {
                if (!IsSustained)
                {
                    IsSustained = true;
                    OnBlowStart?.Invoke();
                }
            }
            else
            {
                if (IsSustained)
                {
                    IsSustained = false;
                    OnBlowEnd?.Invoke();
                }
            }
        }

        public void SimulateShortBlow(float volume, PitchBand band)
        {
            Volume = volume;
            CurrentBand = band;
            shortBlowConsumed = false;
            OnShortBlow?.Invoke(volume, band);
        }

        /// <summary>
        /// 外部调用：重新尝试请求权限（例如用户点击"重试"按钮时）
        /// </summary>
        public void RetryRequestPermission()
        {
            if (isPermissionDenied)
            {
                SetPermissionDenied(false);
                isRequestingPermission = false;
                CheckAndRequestPermission();
            }
        }

        /// <summary>
        /// 外部调用：手动启动麦克风（如果已获得权限但未启动）
        /// </summary>
        public void TryStartMicrophone()
        {
            if (!micReady && HasMicPermission())
            {
                StartCoroutine(InitMicRoutine());
            }
        }
    }
}