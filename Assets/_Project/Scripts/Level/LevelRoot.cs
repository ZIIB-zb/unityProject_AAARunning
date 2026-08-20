using UnityEngine;

namespace VoicePaveRunner
{
    [DisallowMultipleComponent]
    public class LevelRoot : MonoBehaviour
    {
        public static LevelRoot I { get; private set; }

        [Tooltip("关卡预制体根路径，例如 Prefabs/Levels/Level_{0:00}")]
        public string levelPrefabPath = "Prefabs/Levels/Level_{0:00}";

        LevelContainer current;
        GameObject currentInstance;

        public LevelContainer Current => current;

        void Awake()
        {
            I = this;
        }

        void Start()
        {
            Show(GameManager.SelectedLevel);
        }

        public void Show(int levelId)
        {
            UnloadCurrent();

            string path = string.Format(levelPrefabPath, levelId);
            var prefab = Resources.Load<GameObject>(path);
            if (prefab == null)
            {
                Debug.LogError($"[LevelRoot] 未找到关卡预制体: {path}");
                return;
            }

            currentInstance = Instantiate(prefab, transform, false);
            currentInstance.name = prefab.name;
            current = currentInstance.GetComponent<LevelContainer>();
            if (current == null)
            {
                Debug.LogError($"[LevelRoot] 关卡预制体缺少 LevelContainer: {path}");
                return;
            }

            current.Activate();

            var gm = App.I?.GameManager;
            if (gm != null)
            {
                gm.CurrentLevel = current.levelId;
                gm.BaseRunSpeed = current.runSpeed;
                gm.ScrollSpeed = current.scrollSpeed;
                gm.LevelLength = current.levelLength;
                gm.HUD?.SetLevel(current.levelId);
            }

            var cam = App.I?.CameraController;
            if (cam != null)
            {
                cam.scrollSpeed = current.scrollSpeed;
            }

            var player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                player.transform.position = current.GetStartPosition();
                player.baseRunSpeed = current.runSpeed;
                if (cam != null) cam.SetPlayer(player.transform);
            }

            if (gm != null && player != null && cam != null)
            {
                gm.SetCheckpoint(player.transform.position, cam.transform.position.x);
            }
        }

        void UnloadCurrent()
        {
            if (current != null)
            {
                current.Deactivate();
                current = null;
            }
            if (currentInstance != null)
            {
                Destroy(currentInstance);
                currentInstance = null;
            }
        }

        void OnDestroy()
        {
            if (I == this) I = null;
        }

        public void NotifyFinish()
        {
            App.I?.GameManager?.OnLevelComplete();
        }
    }
}
