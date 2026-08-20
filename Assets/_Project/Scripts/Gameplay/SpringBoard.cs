using UnityEngine;

namespace VoicePaveRunner
{
    /// <summary>
    /// 弹力板。玩家靠近并发出短促声音时被弹起，音量越大弹得越高。
    /// </summary>
    public class SpringBoard : MonoBehaviour
    {
        [Header("Force")]
        [Tooltip("基础弹力")]
        public float baseForce = 15f;
        [Tooltip("音量到弹力的倍率")]
        public float volumeMultiplier = 8f;
        [Tooltip("音量归一化最大值，用于消除平台间麦克风增益差异")]
        public float volumeNormalizeMax = 0.1f;

        [Header("Trigger")]
        [Tooltip("X 方向触发范围")]
        public float triggerRangeX = 3f;
        [Tooltip("Y 方向触发范围")]
        public float triggerRangeY = 2f;

        [Header("Visual")]
        public MicIcon icon;

        [Header("Checkpoint")]
        [Tooltip("复活点距离 SpringBoard 触发范围左边界的提前量")]
        public float respawnMargin = 0.5f;

        private bool armed;
        private bool used;
        private bool checkpointRecorded;

        void OnEnable()
        {
            checkpointRecorded = false;
            if (App.I?.MicInput != null)
                App.I.MicInput.OnShortBlow += HandleShortBlow;
        }

        void OnDisable()
        {
            if (App.I?.MicInput != null)
                App.I.MicInput.OnShortBlow -= HandleShortBlow;
        }

        void Update()
        {
            if (used) return;
            bool near = IsPlayerNearby();
            if (near && !armed)
            {
                armed = true;
                icon?.Show();
                RecordCheckpoint();
            }
            else if (!near && armed)
            {
                armed = false;
                icon?.Hide();
            }
        }

        bool IsPlayerNearby()
        {
            if (PlayerController.I == null) return false;
            Vector3 p = PlayerController.I.transform.position;
            float dx = p.x - transform.position.x;
            float dy = p.y - transform.position.y;
            return Mathf.Abs(dx) <= triggerRangeX && dy >= -triggerRangeY && dy <= triggerRangeY * 2f;
        }

        void RecordCheckpoint()
        {
            if (checkpointRecorded) return;
            if (PlayerController.I == null) return;
            if (PlayerController.I.transform.position.x >= transform.position.x) return;

            var gm = App.I?.GameManager;
            if (gm == null) return;

            float playerX = PlayerController.I.transform.position.x;
            float respawnX = transform.position.x - triggerRangeX - respawnMargin;
            float respawnY = PlayerController.I.transform.position.y;

            var cam = Camera.main;
            float cameraX = cam != null ? cam.transform.position.x - (playerX - respawnX) : 0f;

            gm.SetCheckpoint(new Vector3(respawnX, respawnY, 0f), cameraX);
            checkpointRecorded = true;
        }

        public void ResetState()
        {
            used = false;
            armed = false;
            checkpointRecorded = false;
            icon?.Hide();
        }

        void HandleShortBlow(float volume, MicInput.PitchBand band)
        {
            if (used) return;
            if (!armed) return;
            if (App.I?.MicInput?.IsShortBlowConsumed == true) return;

            used = true;
            float threshold = App.I.MicInput.shortThreshold;
            float normalizedVolume = Mathf.InverseLerp(threshold, volumeNormalizeMax, volume);
            float force = baseForce + normalizedVolume * volumeMultiplier;
            PlayerController.I.Bounce(force);

            App.I.MicInput.ConsumeShortBlow();
            App.I.AudioManager.PlaySFX(SFXType.Spring);
            App.I.GameManager.AddCombo();
            App.I.CameraController.Shake(0.15f, 0.2f);

            armed = false;
            icon?.Hide();
        }
    }
}
