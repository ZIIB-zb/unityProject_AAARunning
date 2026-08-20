using System.Collections;
using UnityEngine;

namespace VoicePaveRunner
{
    /// <summary>
    /// 气球方块。场景中预置，短促“啊！”时引爆气球（圆形失活），
    /// 方块（正方形）下降到道路齐平位置后成为地面。
    /// </summary>
    public class BalloonBlock : MonoBehaviour
    {
        [Header("Visuals")]
        public Transform balloonVisual;
        public Transform blockVisual;
        public MicIcon icon;

        [Header("Trigger")]
        [Tooltip("玩家在 X 方向多近时响应短吹")]
        public float triggerRangeX = 4f;
        [Tooltip("玩家在 Y 方向多近时响应短吹")]
        public float triggerRangeY = 6f;

        [Header("Drop")]
        [Tooltip("方块下降持续时间（秒）")]
        public float dropDuration = 0.4f;

        private bool popped;

        public bool IsPopped => popped;

        void OnEnable()
        {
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
            if (popped) return;
            bool show = IsPlayerNearby();
            if (show) icon?.Show();
            else icon?.Hide();
        }

        bool IsPlayerNearby()
        {
            if (PlayerController.I == null) return false;
            Vector3 p = PlayerController.I.transform.position;
            float dx = p.x - transform.position.x;
            float dy = Mathf.Abs(p.y - transform.position.y);
            return Mathf.Abs(dx) <= triggerRangeX && dy <= triggerRangeY;
        }

        void HandleShortBlow(float volume, MicInput.PitchBand band)
        {
            if (popped) return;
            if (!IsPlayerNearby()) return;
            if (App.I?.MicInput?.IsShortBlowConsumed == true) return;

            Pop();
        }

        public void Pop()
        {
            if (popped) return;
            popped = true;

            App.I.MicInput.ConsumeShortBlow();
            App.I.AudioManager.PlaySFX(SFXType.Pop);
            App.I.GameManager.AddCombo();
            App.I.CameraController.Shake(0.1f, 0.15f);

            // 气球消失
            if (balloonVisual != null)
                balloonVisual.gameObject.SetActive(false);

            icon?.Hide();

            // 方块下降到道路齐平位置
            if (blockVisual != null)
                StartCoroutine(DropBlock());
        }

        IEnumerator DropBlock()
        {
            if (blockVisual == null) yield break;

            Vector3 start = blockVisual.localPosition;
            Vector3 end = new Vector3(start.x, 0f, start.z);

            float t = 0f;
            while (t < dropDuration)
            {
                t += Time.deltaTime;
                float p = t / dropDuration;
                // 简单缓出
                blockVisual.localPosition = Vector3.Lerp(start, end, 1f - (1f - p) * (1f - p));
                yield return null;
            }
            blockVisual.localPosition = end;

            // 标记为地面，移除障碍物组件
            blockVisual.tag = "Ground";
            blockVisual.gameObject.layer = LayerMask.NameToLayer("Ground");
            var obs = blockVisual.GetComponent<Obstacle>();
            if (obs != null) Destroy(obs);

            // 如果子方块上有 Rigidbody2D，确保它停下来
            var rb = blockVisual.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
                rb.isKinematic = true;
            }
        }
    }
}
