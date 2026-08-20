using UnityEngine;

namespace VoicePaveRunner
{
    /// <summary>
    /// Road_Invisible 的标记组件。被 ContinuousRoadBuilder 扫描并逐个激活。
    /// 挂载到 Road_Invisible 预制体的根节点上（根节点始终 active）。
    /// 初始时道路本体（碰撞器 + Sprite）隐藏，只显示一张黑色提示图片；
    /// 长音铺路激活后，道路本体显示，提示图片变为白色。
    /// </summary>
    public class RoadActivatable : MonoBehaviour
    {
        [Tooltip("道路本体：包含碰撞器与主 Sprite，初始隐藏，激活后显示")]
        public GameObject body;
        [Tooltip("提示文字图片，初始黑色，激活后变白")]
        public SpriteRenderer label;

        [Tooltip("提示图片初始颜色")]
        public Color inactiveColor = Color.black;
        [Tooltip("提示图片激活后颜色")]
        public Color activeColor = Color.white;

        /// <summary>是否已被铺路激活。</summary>
        public bool IsActivated { get; private set; }

        void Awake()
        {
            if (body != null) body.SetActive(false);
            if (label != null) label.color = inactiveColor;
            IsActivated = false;
        }

        /// <summary>被 ContinuousRoadBuilder 调用：显示道路本体并将提示图片变为白色。</summary>
        public void Activate()
        {
            if (IsActivated) return;
            IsActivated = true;
            if (body != null) body.SetActive(true);
            if (label != null) label.color = activeColor;
        }
    }
}
