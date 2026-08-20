using UnityEngine;

namespace VoicePaveRunner
{
    [DisallowMultipleComponent]
    public class LevelContainer : MonoBehaviour
    {
        [Tooltip("关卡 ID, 范围 1-10, 必须与 LevelSelect 按钮一致")]
        public int levelId = 1;

        [Tooltip("该关卡是否默认解锁")]
        public bool startUnlocked = false;

        [Tooltip("玩家进入关卡时的初始位置（拖入一个空对象或地板块）")]
        public Transform playerStart;

        [Tooltip("该关卡的结束触发器")]
        public Transform finishPoint;

        [Header("关卡参数（运行时使用, 可在 GameManager 之外覆盖）")]
        public float scrollSpeed = 2.75f;
        public float runSpeed = 3.55f;
        public float levelLength = 180f;
        public int star2Score = 400;
        public int star3Score = 850;

        [Header("关卡状态（运行时切换）")]
        [SerializeField] bool isActive = false;

        public bool IsActive => isActive;

        void OnEnable()
        {
            isActive = true;
            if (finishPoint != null)
                levelLength = finishPoint.position.x;
        }

        void OnDisable()
        {
            isActive = false;
        }

        public void Activate()
        {
            gameObject.SetActive(true);
            isActive = true;
        }

        public void Deactivate()
        {
            isActive = false;
            gameObject.SetActive(false);
        }

        public Vector3 GetStartPosition()
        {
            if (playerStart != null) return playerStart.position;
            return transform.position;
        }
    }
}
