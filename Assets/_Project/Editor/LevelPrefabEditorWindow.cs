using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace VoicePaveRunner.Editor
{
    /// <summary>
    /// 关卡预制体编辑器：把 Resources/Prefabs/Levels 下的关卡预制体加载到场景，
    /// 编辑后保存回预制体 asset。提供自动网格对齐和快速追加物体功能。
    /// </summary>
    enum PrefabNodeType { Road, InvisibleRoad, Balloon, SpringBoard, Obstacle }

    public class LevelPrefabEditorWindow : EditorWindow
    {
        const float CellSize = 1.5f;
        const string PreviewRootName = "LevelPrefabEditor_Preview";

        int selectedLevelId = 1;
        float snapIncrement = 1.5f;

        [MenuItem("Voice Pave Runner/Level Prefab Editor")]
        static void Open()
        {
            GetWindow<LevelPrefabEditorWindow>("Level Prefab");
        }

        void OnGUI()
        {
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("关卡预制体编辑器", EditorStyles.boldLabel);
            EditorGUILayout.Space(5);

            selectedLevelId = EditorGUILayout.IntSlider("关卡 ID", selectedLevelId, 1, 10);

            EditorGUILayout.Space(10);

            if (GUILayout.Button("加载预制体到场景", GUILayout.Height(32)))
                LoadPreview();

            EditorGUILayout.Space(5);

            using (new EditorGUI.DisabledGroupScope(GameObject.Find(PreviewRootName) == null))
            {
                if (GUILayout.Button("保存回预制体", GUILayout.Height(32)))
                    SaveToPrefab();
            }

            EditorGUILayout.Space(5);

            using (new EditorGUI.DisabledGroupScope(GameObject.Find(PreviewRootName) == null))
            {
                if (GUILayout.Button("清除场景预览", GUILayout.Height(24)))
                    ClearPreview();
            }

            EditorGUILayout.Space(15);
            EditorGUILayout.LabelField("快速搭建", EditorStyles.boldLabel);
            snapIncrement = EditorGUILayout.FloatField("网格间距", snapIncrement);

            using (new EditorGUI.DisabledGroupScope(GameObject.Find(PreviewRootName) == null))
            {
                if (GUILayout.Button("对齐所有物体到网格", GUILayout.Height(24)))
                    SnapAllToGrid();

                EditorGUILayout.Space(5);

                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button("+路", GUILayout.Height(28))) AppendNode(PrefabNodeType.Road);
                if (GUILayout.Button("+隐形路", GUILayout.Height(28))) AppendNode(PrefabNodeType.InvisibleRoad);
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button("+气球", GUILayout.Height(28))) AppendNode(PrefabNodeType.Balloon);
                if (GUILayout.Button("+弹簧", GUILayout.Height(28))) AppendNode(PrefabNodeType.SpringBoard);
                if (GUILayout.Button("+障碍", GUILayout.Height(28))) AppendNode(PrefabNodeType.Obstacle);
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button("+空隙", GUILayout.Height(24))) AppendGap();
                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.Space(15);
            DrawHelp();
        }

        void DrawHelp()
        {
            EditorGUILayout.LabelField("使用说明", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "1. 选择关卡 ID，点击 [加载预制体到场景]\n" +
                "2. 在 Scene 视图里拖动、复制、删除方块/道路/障碍\n" +
                "3. 用 [+路][+气球] 等按钮在末尾快速追加，用 [+空隙] 留空\n" +
                "4. 点击 [对齐所有物体到网格] 自动吸附 X\n" +
                "5. 点击 [保存回预制体] 覆盖原 prefab\n" +
                "6. [清除场景预览] 删除编辑器临时对象（不保存改动）", MessageType.Info);
        }

        #region Load / Save / Clear

        string GetPrefabPath() => $"Assets/_Project/Resources/Prefabs/Levels/Level_{selectedLevelId:00}.prefab";

        void LoadPreview()
        {
            ClearPreview();

            string prefabPath = GetPrefabPath();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                EditorUtility.DisplayDialog("未找到预制体", $"找不到 {prefabPath}", "确定");
                return;
            }

            var root = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            if (root == null)
            {
                EditorUtility.DisplayDialog("实例化失败", "无法实例化预制体。", "确定");
                return;
            }

            root.name = PreviewRootName;
            root.transform.position = Vector3.zero;
            root.SetActive(true);

            // 解锁预制体连接，允许在场景中自由编辑
            PrefabUtility.UnpackPrefabInstance(root, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);

            Selection.activeGameObject = root;
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log($"[LevelPrefabEditor] 已加载 {prefabPath}");
        }

        void SaveToPrefab()
        {
            var root = GameObject.Find(PreviewRootName);
            if (root == null)
            {
                EditorUtility.DisplayDialog("未找到预览", "请先点击 [加载预制体到场景]。", "确定");
                return;
            }

            string prefabPath = GetPrefabPath();

            // 改回原始名称再保存
            root.name = $"Level_{selectedLevelId:00}";

            // 移除空隙标记
            var markers = root.transform.Cast<Transform>().Where(t => t.name.StartsWith("GapMarker")).ToArray();
            foreach (var m in markers)
                DestroyImmediate(m.gameObject);

            // 确保层级正确
            root.transform.SetParent(null, false);

            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);

            // 恢复预览名称
            root.name = PreviewRootName;

            AssetDatabase.Refresh();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log($"[LevelPrefabEditor] 已保存到 {prefabPath}");
        }

        static void ClearPreview()
        {
            var root = GameObject.Find(PreviewRootName);
            if (root != null)
            {
                Undo.DestroyObjectImmediate(root);
                EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            }
        }

        #endregion

        #region Quick Build

        void SnapAllToGrid()
        {
            var root = GameObject.Find(PreviewRootName);
            if (root == null) return;

            foreach (Transform t in root.transform)
            {
                var pos = t.position;
                float snappedX = Mathf.Round(pos.x / snapIncrement) * snapIncrement;
                float snappedY = Mathf.Round(pos.y / snapIncrement) * snapIncrement;
                t.position = new Vector3(snappedX, snappedY, pos.z);
            }

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("[LevelPrefabEditor] 已对齐所有物体到网格。");
        }

        float GetPreviewRightEdge()
        {
            var root = GameObject.Find(PreviewRootName);
            if (root == null) return 0f;
            float maxX = -99999f;
            foreach (Transform t in root.transform)
            {
                if (t.name.StartsWith("GapMarker")) continue;
                maxX = Mathf.Max(maxX, t.position.x);
            }
            return maxX < -99990f ? 0f : maxX;
        }

        // 是否已存在真实物体（排除空隙标记）
        bool HasAnyNode()
        {
            var root = GameObject.Find(PreviewRootName);
            if (root == null) return false;
            foreach (Transform t in root.transform)
            {
                if (t.name.StartsWith("GapMarker")) continue;
                return true;
            }
            return false;
        }

        void AppendNode(PrefabNodeType type)
        {
            var root = GameObject.Find(PreviewRootName);
            if (root == null) return;

            // 第一个物体固定在 x=0, y=-4.5；之后每个 x+1.5，y 不变
            float x = HasAnyNode() ? GetPreviewRightEdge() + CellSize : 0f;
            float y = -4.5f;

            GameObject prefab = null;
            switch (type)
            {
                case PrefabNodeType.Road: prefab = LoadPrefab("Road_Entity"); break;
                case PrefabNodeType.InvisibleRoad: prefab = LoadPrefab("Road_Invisible"); break;
                case PrefabNodeType.Balloon: prefab = LoadPrefab("Balloon_Block"); break;
                case PrefabNodeType.SpringBoard: prefab = LoadPrefab("SpringBoard"); break;
                case PrefabNodeType.Obstacle: prefab = LoadPrefab("WallBoard"); break;
            }

            if (prefab == null) return;
            var go = PrefabUtility.InstantiatePrefab(prefab, root.transform) as GameObject;
            if (go == null) return;
            go.name = $"{prefab.name}_{x:F2}";
            go.transform.position = new Vector3(x, y, 0f);
            Selection.activeGameObject = go;
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        }

        void AppendGap()
        {
            var root = GameObject.Find(PreviewRootName);
            if (root == null) return;

            float gapX = GetPreviewRightEdge() + CellSize;
            var marker = new GameObject($"GapMarker_{gapX:F2}");
            marker.transform.SetParent(root.transform, false);
            marker.transform.position = new Vector3(gapX, -3f, 0f);
            marker.tag = "EditorOnly";
            Selection.activeGameObject = marker;
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        }

        static GameObject LoadPrefab(string name)
        {
            return AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/_Project/Resources/Prefabs/MapBlocks/{name}.prefab");
        }

        #endregion
    }
}
