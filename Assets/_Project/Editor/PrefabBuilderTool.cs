using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using VoicePaveRunner;
using System.IO;

namespace VoicePaveRunner.Editor
{
    public class PrefabBuilderTool : EditorWindow
    {
        /// <summary> 统一的方块尺寸（正方形边长） </summary>
        const float CellSize = 1.5f;

        [MenuItem("Voice Pave Runner/Build Prefabs")]
        static void BuildPrefabs()
        {
            string folder = "Assets/_Project/Resources/Prefabs";
            if (!AssetDatabase.IsValidFolder(folder))
                AssetDatabase.CreateFolder("Assets/_Project/Resources", "Prefabs");

            string uiFolder = folder + "/UI";
            if (!AssetDatabase.IsValidFolder(uiFolder))
                AssetDatabase.CreateFolder(folder, "UI");

            BuildRoadEntity(folder + "/Road_Entity.prefab");
            BuildRoadInvisible(folder + "/Road_Invisible.prefab");
            BuildBalloonBlock(folder + "/Balloon_Block.prefab");
            BuildSpringBoard(folder + "/SpringBoard.prefab");
            BuildTriggerBoard(folder + "/TriggerBoard.prefab");
            BuildWallBoard(folder + "/WallBoard.prefab");
            BuildSoundWave(folder + "/SoundWave.prefab");
            BuildLevelButton(uiFolder + "/Button_Level.prefab");

            AssetDatabase.SaveAssets();
            Debug.Log("[PrefabBuilderTool] 6 Prefabs + SoundWave + UI built.");
        }

        // ── Road_Entity: 正方形，基础道路方块 ──
        static void BuildRoadEntity(string path)
        {
            var go = NewGroundSquare("Road_Entity");
            Save(go, path);
        }

        // ── Road_Invisible: 长音铺路时逐个激活 ──
        //   根节点常驻，仅显示黑色提示图片(a.png)；
        //   Body(碰撞器+主 Sprite)初始隐藏，激活后显示且提示图片变白。
        static void BuildRoadInvisible(string path)
        {
            var root = new GameObject("Road_Invisible");
            root.layer = LayerMask.NameToLayer("Ground");
            var activatable = root.AddComponent<RoadActivatable>();

            // Body: 道路本体，初始隐藏
            var body = NewGroundSquare("Body");
            body.transform.SetParent(root.transform, false);
            body.SetActive(false);

            // Label: 提示文字图片，初始黑色
            var label = new GameObject("Label");
            label.layer = LayerMask.NameToLayer("Ground");
            label.transform.SetParent(root.transform, false);
            var labelSr = label.AddComponent<SpriteRenderer>();
            labelSr.sortingOrder = 1;
            labelSr.color = Color.black;
            var aSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Images/a.png");
            if (aSprite != null) labelSr.sprite = aSprite;
            else Debug.LogWarning("[PrefabBuilderTool] Assets/Images/a.png 未找到");

            activatable.body = body;
            activatable.label = labelSr;
            activatable.inactiveColor = Color.black;
            activatable.activeColor = Color.white;

            Save(root, path);
        }

        // ── Balloon_Block: 圆形气球 + 正方形方块 ──
        static void BuildBalloonBlock(string path)
        {
            var root = new GameObject("Balloon_Block");
            var bb = root.AddComponent<BalloonBlock>();

            var balloon = new GameObject("Balloon");
            balloon.transform.SetParent(root.transform);
            balloon.transform.localPosition = new Vector3(0f, 3.5f, 0f);
            balloon.AddComponent<SpriteRenderer>().sortingOrder = 1;
            var bc = balloon.AddComponent<CircleCollider2D>();
            bc.isTrigger = true;
            bc.radius = 0.4f;

            var block = new GameObject("Block");
            block.transform.SetParent(root.transform);
            block.transform.localPosition = new Vector3(0f, 2f, 0f);
            block.AddComponent<SpriteRenderer>().sortingOrder = 0;
            var box = block.AddComponent<BoxCollider2D>();
            box.size = new Vector2(CellSize, CellSize);
            block.AddComponent<Obstacle>();

            var iconGo = new GameObject("Icon");
            iconGo.transform.SetParent(root.transform);
            iconGo.transform.localPosition = new Vector3(0f, 4.6f, 0f);
            iconGo.AddComponent<SpriteRenderer>().sortingOrder = 5;
            var icon = iconGo.AddComponent<MicIcon>();

            bb.balloonVisual = balloon.transform;
            bb.blockVisual = block.transform;
            bb.icon = icon;
            Save(root, path);
        }

        // ── SpringBoard: 长方形弹力板 ──
        static void BuildSpringBoard(string path)
        {
            var root = new GameObject("SpringBoard");
            root.tag = "Ground";
            root.AddComponent<SpriteRenderer>().sortingOrder = 0;
            var col = root.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(CellSize, 0.5f);
            var spring = root.AddComponent<SpringBoard>();

            var iconGo = new GameObject("Icon");
            iconGo.transform.SetParent(root.transform);
            iconGo.transform.localPosition = new Vector3(0f, 0.8f, 0f);
            iconGo.AddComponent<SpriteRenderer>().sortingOrder = 5;
            var icon = iconGo.AddComponent<MicIcon>();
            spring.icon = icon;

            Save(root, path);
        }

        // ── TriggerBoard: 触发器提示方块 ──
        static void BuildTriggerBoard(string path)
        {
            var root = new GameObject("TriggerBoard");
            var col = root.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(CellSize, CellSize);

            var iconGo = new GameObject("Icon");
            iconGo.transform.SetParent(root.transform, false);
            iconGo.transform.localPosition = new Vector3(0f, 0.5f, 0f);
            iconGo.AddComponent<SpriteRenderer>().sortingOrder = 6;
            var icon = iconGo.AddComponent<MicIcon>();

            var trigger = root.AddComponent<TriggerBoard>();
            trigger.icon = icon;
            Save(root, path);
        }

        // ── WallBoard: 墙壁方块 ──
        static void BuildWallBoard(string path)
        {
            var go = new GameObject("WallBoard");
            go.tag = "Obstacle";
            go.AddComponent<SpriteRenderer>().sortingOrder = 0;
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(CellSize, CellSize);
            go.AddComponent<Obstacle>();
            Save(go, path);
        }

        // ── SoundWave: 音波特效 ──
        static void BuildSoundWave(string path)
        {
            var go = new GameObject("SoundWave");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 4;
            sr.color = new Color(1f, 1f, 1f, 0.5f);
            go.AddComponent<SoundWaveEffect>();
            Save(go, path);
        }

        // ── Button_Level: 选关按钮 ──
        static void BuildLevelButton(string path)
        {
            var root = new GameObject(Path.GetFileNameWithoutExtension(path));
            var canvasGroup = root.AddComponent<CanvasGroup>();
            var img = root.AddComponent<Image>();
            img.color = new Color(0.2f, 0.6f, 0.9f);
            var btn = root.AddComponent<Button>();
            btn.targetGraphic = img;

            var txtObj = new GameObject("Text");
            txtObj.transform.SetParent(root.transform);
            var txtRect = txtObj.AddComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.offsetMin = Vector2.zero;
            txtRect.offsetMax = Vector2.zero;
            var txt = txtObj.AddComponent<Text>();
            txt.alignment = TextAnchor.MiddleCenter;
            txt.fontSize = 48;
            txt.text = "1";
            txt.color = Color.white;

            var lockObj = new GameObject("LockIcon");
            lockObj.transform.SetParent(root.transform);
            var lockImg = lockObj.AddComponent<Image>();
            lockImg.color = Color.gray;
            var lockRect = lockObj.GetComponent<RectTransform>();
            lockRect.anchorMin = new Vector2(0.5f, 0.5f);
            lockRect.anchorMax = new Vector2(0.5f, 0.5f);
            lockRect.sizeDelta = new Vector2(60f, 60f);
            lockRect.anchoredPosition = Vector2.zero;

            var starsObj = new GameObject("Stars");
            starsObj.transform.SetParent(root.transform);
            var starsRect = starsObj.AddComponent<RectTransform>();
            starsRect.anchorMin = new Vector2(0.5f, 0f);
            starsRect.anchorMax = new Vector2(0.5f, 0f);
            starsRect.pivot = new Vector2(0.5f, 0f);
            starsRect.sizeDelta = new Vector2(120f, 30f);
            starsRect.anchoredPosition = new Vector2(0f, 5f);

            for (int i = 0; i < 3; i++)
            {
                var star = new GameObject($"Star{i + 1}");
                star.transform.SetParent(starsObj.transform);
                var starImg = star.AddComponent<Image>();
                starImg.color = Color.yellow;
                var starRect = star.GetComponent<RectTransform>();
                starRect.anchorMin = new Vector2(0.33f * i, 0f);
                starRect.anchorMax = new Vector2(0.33f * (i + 1), 1f);
                starRect.offsetMin = Vector2.zero;
                starRect.offsetMax = Vector2.zero;
            }

            Save(root, path);
        }

        // ── 工具方法 ──

        static GameObject NewGroundSquare(string name)
        {
            var go = new GameObject(name);
            go.tag = "Ground";
            go.layer = LayerMask.NameToLayer("Ground");
            go.AddComponent<SpriteRenderer>().sortingOrder = 0;
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(CellSize, CellSize);
            return go;
        }

        static void Save(GameObject go, string path)
        {
            PrefabUtility.SaveAsPrefabAsset(go, path, out bool success);
            if (!success)
                Debug.LogWarning($"[PrefabBuilderTool] Failed to save prefab: {path}");
            DestroyImmediate(go);
        }
    }
}
