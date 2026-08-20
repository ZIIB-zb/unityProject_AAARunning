using UnityEngine;

namespace VoicePaveRunner
{
    /// <summary>
    /// 触发器提示板。玩家进入触发器区域时显示闪烁的麦克风图标，
    /// 提示玩家开始发声（长按铺路 / 短音引爆 / 短音弹跳）。
    /// 挂载到 TriggerBoard 预制体根节点。
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class TriggerBoard : MonoBehaviour
    {
        [Tooltip("关联的麦克风图标（子节点）")]
        public MicIcon icon;

        [Tooltip("复活点距离 TriggerBoard 左边界的提前量")]
        public float respawnMargin = 1.5f;

        void Reset()
        {
            var col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
            if (icon == null) icon = GetComponentInChildren<MicIcon>();
        }

        void OnEnable()
        {
            icon?.Hide();
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other == null) return;
            if (!other.CompareTag("Player")) return;
            icon?.Show();

            // 只记录从左侧进入 TriggerBoard 的检查点，避免倒退时覆盖为更晚的位置
            if (other.transform.position.x >= transform.position.x) return;

            var gm = App.I?.GameManager;
            if (gm == null) return;

            var col = GetComponent<Collider2D>();
            float halfWidth = col != null ? col.bounds.extents.x : 2.5f;
            float playerX = other.transform.position.x;
            float respawnX = transform.position.x - halfWidth - respawnMargin;
            float respawnY = other.transform.position.y;

            var cam = Camera.main;
            float cameraX = cam != null ? cam.transform.position.x - (playerX - respawnX) : 0f;

            gm.SetCheckpoint(new Vector3(respawnX, respawnY, 0f), cameraX);
        }

        void OnTriggerStay2D(Collider2D other)
        {
            if (other == null) return;
            if (!other.CompareTag("Player")) return;
            icon?.Show();
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (other == null) return;
            if (!other.CompareTag("Player")) return;
            icon?.Hide();
        }
    }
}
