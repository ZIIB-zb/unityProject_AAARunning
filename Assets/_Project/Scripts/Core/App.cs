using UnityEngine;

namespace VoicePaveRunner
{
    public class App : MonoBehaviour
    {
        public static App I { get; private set; }

        public GameAssets Assets;
        public GameManager GameManager;
        public MicInput MicInput;
        public AudioManager AudioManager;
        public ObjectPool ObjectPool;

        void Awake()
        {
            if (I != null)
            {
                Destroy(gameObject);
                return;
            }

            I = this;
            DontDestroyOnLoad(gameObject);
            Time.timeScale = 1f;

            if (Assets == null)
                Assets = Resources.Load<GameAssets>("GameAssets");

            GameManager = GetComponent<GameManager>();
            MicInput = GetComponent<MicInput>();
            AudioManager = GetComponent<AudioManager>();
            ObjectPool = GetComponent<ObjectPool>();

            if (GameManager == null) GameManager = gameObject.AddComponent<GameManager>();
            if (MicInput == null) MicInput = gameObject.AddComponent<MicInput>();
            if (AudioManager == null) AudioManager = gameObject.AddComponent<AudioManager>();
            if (ObjectPool == null) ObjectPool = gameObject.AddComponent<ObjectPool>();

            RegisterPrefabs();
        }

        public CameraController CameraController => GameManager?.CameraController ?? UnityEngine.Object.FindObjectOfType<CameraController>();

        void RegisterPrefabs()
        {
            // 对象池仅管理音波特效；道路块均为场景预置（Road_Entity / Road_Invisible）
            ObjectPool.Register("SoundWave", Resources.Load<GameObject>("Prefabs/SoundWave"), 5);
        }
    }
}
