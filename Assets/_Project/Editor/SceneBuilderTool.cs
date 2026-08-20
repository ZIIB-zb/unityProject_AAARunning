using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using VoicePaveRunner;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace VoicePaveRunner.Editor
{
    public class SceneBuilderTool : EditorWindow
    {
        [MenuItem("Voice Pave Runner/Build Scenes")]
        static void BuildScenes()
        {
            EnsureTagsAndLayers();

            string scenesFolder = "Assets/_Project/Scenes";
            if (!AssetDatabase.IsValidFolder(scenesFolder))
                AssetDatabase.CreateFolder("Assets/_Project", "Scenes");

            BuildMainMenu(scenesFolder + "/MainMenu.unity");
            BuildLevelSelect(scenesFolder + "/LevelSelect.unity");
            BuildGamePlay(scenesFolder + "/GamePlay.unity");

            AssetDatabase.SaveAssets();
            Debug.Log("[SceneBuilderTool] Scenes built.");
        }

        static void EnsureTagsAndLayers()
        {
            AddTag("Player");
            AddTag("Ground");
            AddTag("Obstacle");
            AddLayer("Ground");
        }

        static void AddTag(string tag)
        {
            SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty tagsProp = tagManager.FindProperty("tags");
            for (int i = 0; i < tagsProp.arraySize; i++)
            {
                if (tagsProp.GetArrayElementAtIndex(i).stringValue == tag)
                    return;
            }
            tagsProp.arraySize++;
            tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = tag;
            tagManager.ApplyModifiedProperties();
        }

        static void AddLayer(string layer)
        {
            SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layersProp = tagManager.FindProperty("layers");
            for (int i = 0; i < layersProp.arraySize; i++)
            {
                if (layersProp.GetArrayElementAtIndex(i).stringValue == layer)
                    return;
            }
            for (int i = 8; i < layersProp.arraySize; i++)
            {
                if (string.IsNullOrEmpty(layersProp.GetArrayElementAtIndex(i).stringValue))
                {
                    layersProp.GetArrayElementAtIndex(i).stringValue = layer;
                    tagManager.ApplyModifiedProperties();
                    return;
                }
            }
        }

        static void BuildMainMenu(string path)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera("Main Camera", Color.black, 5f);
            CreateLight();
            CreateAppSingleton();
            CreateBackground();
            CreateEventSystem();

            var canvas = CreateCanvas("Canvas");
            CreateText("Title", canvas.transform, "Voice Pave Runner", 72, Color.white,
                new Vector2(0.5f, 0.8f), new Vector2(0.5f, 0.8f), Vector2.zero, new Vector2(800f, 120f));
            CreateButton("StartButton", canvas.transform, "开始游戏",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(400f, 100f));
            CreateButton("QuitButton", canvas.transform, "退出",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -80f), new Vector2(400f, 100f));

            var menuGo = new GameObject("MainMenuUI");
            menuGo.AddComponent<MainMenuUI>();

            EditorSceneManager.SaveScene(scene, path);
        }

        static void BuildLevelSelect(string path)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera("Main Camera", Color.black, 5f);
            CreateLight();
            CreateAppSingleton();
            CreateBackground();
            CreateEventSystem();

            var canvas = CreateCanvas("Canvas");
            CreateText("Title", canvas.transform, "选择关卡", 72, Color.white,
                new Vector2(0.5f, 0.9f), new Vector2(0.5f, 0.9f), Vector2.zero, new Vector2(600f, 120f));
            CreateButton("BackButton", canvas.transform, "返回",
                new Vector2(0.1f, 0.9f), new Vector2(0.1f, 0.9f), Vector2.zero, new Vector2(180f, 80f));

            var gridGo = new GameObject("LevelGrid");
            gridGo.transform.SetParent(canvas.transform, false);
            var gridRect = gridGo.AddComponent<RectTransform>();
            gridRect.anchorMin = new Vector2(0.5f, 0.5f);
            gridRect.anchorMax = new Vector2(0.5f, 0.5f);
            gridRect.pivot = new Vector2(0.5f, 0.5f);
            gridRect.sizeDelta = new Vector2(900f, 1200f);
            gridRect.anchoredPosition = new Vector2(0f, -60f);
            var gridGroup = gridGo.AddComponent<GridLayoutGroup>();
            gridGroup.cellSize = new Vector2(220f, 220f);
            gridGroup.spacing = new Vector2(40f, 40f);
            gridGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridGroup.constraintCount = 4;

            var selectorGo = new GameObject("LevelSelectUI");
            var selector = selectorGo.AddComponent<LevelSelectUI>();
            selector.gridParent = gridGo.transform;
            selector.buttonPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Resources/Prefabs/UI/Button_Level.prefab");

            EditorSceneManager.SaveScene(scene, path);
        }

        static void BuildGamePlay(string path)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = CreateCamera("Main Camera", new Color(0.15f, 0.15f, 0.2f), 5f);
            camGo.AddComponent<CameraController>();
            CreateLight();
            CreateAppSingleton();
            CreateEventSystem();

            CreatePlayer();
            CreateLevelRoot();

            var canvas = CreateCanvas("Canvas");
            BuildHUD(canvas.transform);
            BuildPausePanel(canvas.transform);
            BuildTutorialPanel(canvas.transform);
            BuildResultPanel(canvas.transform);
            BuildDebugPanel(canvas.transform);

            EditorSceneManager.SaveScene(scene, path);
        }

        static void CreateLevelRoot()
        {
            var go = new GameObject("LevelRoot");
            var root = go.AddComponent<LevelRoot>();
            root.levelPrefabPath = "Prefabs/Levels/Level_{0:00}";
        }

        // ══════════════════════════════════════════════════
        //  UI / HUD / 面板构建
        // ══════════════════════════════════════════════════

        static void BuildHUD(Transform canvas)
        {
            var hudGo = new GameObject("HUD");
            hudGo.transform.SetParent(canvas, false);
            var hud = hudGo.AddComponent<HUD>();

            hud.levelText = CreateText("LevelText", canvas, "Level 1", 48, Color.white,
                new Vector2(0.05f, 0.95f), new Vector2(0.05f, 0.95f), new Vector2(20f, -20f), new Vector2(300f, 60f));
            hud.scoreText = CreateText("ScoreText", canvas, "0", 48, Color.yellow,
                new Vector2(0.5f, 0.95f), new Vector2(0.5f, 0.95f), new Vector2(0f, -20f), new Vector2(200f, 60f));
            hud.comboText = CreateText("ComboText", canvas, "", 48, Color.cyan,
                new Vector2(0.75f, 0.95f), new Vector2(0.75f, 0.95f), new Vector2(0f, -20f), new Vector2(200f, 60f));
            CreateButton("PauseButton", canvas, "||",
                new Vector2(0.95f, 0.95f), new Vector2(0.95f, 0.95f), new Vector2(-20f, -20f), new Vector2(80f, 80f));

            hud.volumeBar = CreateSlider("VolumeBar", canvas,
                new Vector2(0.05f, 0.88f), new Vector2(0.05f, 0.88f), new Vector2(20f, -80f), new Vector2(250f, 30f));
            hud.progressBar = CreateSlider("ProgressBar", canvas,
                new Vector2(0.5f, 0.05f), new Vector2(0.5f, 0.05f), Vector2.zero, new Vector2(800f, 30f));
        }

        static void BuildPausePanel(Transform canvas)
        {
            var panel = CreatePanel("PausePanel", canvas, new Color(0f, 0f, 0f, 0.85f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(600f, 700f));
            panel.SetActive(false);

            CreateText("Title", panel.transform, "暂停", 64, Color.white,
                new Vector2(0.5f, 0.8f), new Vector2(0.5f, 0.8f), Vector2.zero, new Vector2(400f, 100f));
            CreateButton("ResumeButton", panel.transform, "继续游戏",
                new Vector2(0.5f, 0.55f), new Vector2(0.5f, 0.55f), Vector2.zero, new Vector2(400f, 100f));
            CreateButton("RestartButton", panel.transform, "重新开始",
                new Vector2(0.5f, 0.38f), new Vector2(0.5f, 0.38f), Vector2.zero, new Vector2(400f, 100f));
            CreateButton("HomeButton", panel.transform, "返回首页",
                new Vector2(0.5f, 0.21f), new Vector2(0.5f, 0.21f), Vector2.zero, new Vector2(400f, 100f));
        }

        static void BuildTutorialPanel(Transform canvas)
        {
            var panel = CreatePanel("TutorialPanel", canvas, new Color(0f, 0f, 0f, 0.8f),
                new Vector2(0.5f, 0.7f), new Vector2(0.5f, 0.7f), Vector2.zero, new Vector2(900f, 400f));
            panel.SetActive(false);

            var txtGo = new GameObject("Text");
            txtGo.transform.SetParent(panel.transform, false);
            var txt = txtGo.AddComponent<Text>();
            txt.text = "长按“啊”持续铺路\n短“啊！”引爆气球\n在弹力板前短“啊！”跳跃";
            txt.fontSize = 48;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.white;
            var rect = txt.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        static void BuildResultPanel(Transform canvas)
        {
            var panel = CreatePanel("ResultPanel", canvas, new Color(0f, 0f, 0f, 0.9f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(800f, 900f));
            panel.SetActive(false);

            var resultTitle = CreateText("ResultTitle", panel.transform, "", 72, Color.white,
                new Vector2(0.5f, 0.85f), new Vector2(0.5f, 0.85f), Vector2.zero, new Vector2(700f, 120f));

            BuildWinContent(panel.transform);
            BuildFailContent(panel.transform);

            var rp = panel.AddComponent<ResultPanel>();
            rp.winPanel = panel.transform.Find("WinContent").gameObject;
            rp.failPanel = panel.transform.Find("FailContent").gameObject;
            rp.resultTitle = resultTitle;
        }

        static void BuildWinContent(Transform parent)
        {
            var win = CreatePanel("WinContent", parent, new Color(1f, 1f, 1f, 0f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(800f, 900f));
            win.SetActive(false);

            CreateStars("Stars", win.transform, new Vector2(0.5f, 0.65f), new Vector2(300f, 80f));
            CreateButton("NextButton", win.transform, "下一关",
                new Vector2(0.5f, 0.45f), new Vector2(0.5f, 0.45f), Vector2.zero, new Vector2(400f, 100f));
            CreateButton("RestartButton", win.transform, "重新开始",
                new Vector2(0.5f, 0.28f), new Vector2(0.5f, 0.28f), Vector2.zero, new Vector2(400f, 100f));
            CreateButton("HomeButton", win.transform, "返回首页",
                new Vector2(0.5f, 0.11f), new Vector2(0.5f, 0.11f), Vector2.zero, new Vector2(400f, 100f));
        }

        static void BuildFailContent(Transform parent)
        {
            var fail = CreatePanel("FailContent", parent, new Color(1f, 1f, 1f, 0f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(800f, 900f));
            fail.SetActive(false);

            CreateButton("RestartButton", fail.transform, "重新开始",
                new Vector2(0.5f, 0.45f), new Vector2(0.5f, 0.45f), Vector2.zero, new Vector2(400f, 100f));
            CreateButton("HomeButton", fail.transform, "返回首页",
                new Vector2(0.5f, 0.28f), new Vector2(0.5f, 0.28f), Vector2.zero, new Vector2(400f, 100f));
        }

        static void BuildDebugPanel(Transform canvas)
        {
            var panel = CreatePanel("DebugPanel", canvas, new Color(0f, 0f, 0f, 0.7f),
                new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(20f, 20f), new Vector2(360f, 360f));

            CreateText("DebugTitle", panel.transform, "调试输入", 28, Color.yellow,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -10f), new Vector2(300f, 40f));

            float y = -55f;
            float step = 60f;
            CreateButton("HoldButton", panel.transform, "长按铺路",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, y), new Vector2(320f, 50f));
            y -= step;
            CreateButton("LowButton", panel.transform, "低音短吹",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, y), new Vector2(320f, 50f));
            y -= step;
            CreateButton("MidButton", panel.transform, "中音短吹",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, y), new Vector2(320f, 50f));
            y -= step;
            CreateButton("HighButton", panel.transform, "高音短吹",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, y), new Vector2(320f, 50f));
            y -= step;
            CreateButton("BigJumpButton", panel.transform, "大跳",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, y), new Vector2(320f, 50f));

            panel.AddComponent<DebugInputPanel>();
        }

        static void CreateStars(string name, Transform parent, Vector2 anchor, Vector2 size)
        {
            var starsGo = new GameObject(name);
            starsGo.transform.SetParent(parent, false);
            var rect = starsGo.AddComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = Vector2.zero;

            for (int i = 0; i < 3; i++)
            {
                CreateImage($"Star{i + 1}", starsGo.transform, Color.yellow,
                    new Vector2(0.33f * i, 0f), new Vector2(0.33f * (i + 1), 1f), Vector2.zero, Vector2.zero);
            }
        }

        static GameObject CreateAppSingleton()
        {
            var go = new GameObject("App");
            go.AddComponent<App>();
            go.AddComponent<GameManager>();
            go.AddComponent<MicInput>();
            go.AddComponent<AudioManager>();
            go.AddComponent<ObjectPool>();
            return go;
        }

        static GameObject CreateCamera(string name, Color bg, float orthoSize)
        {
            var go = new GameObject(name);
            go.tag = "MainCamera";
            var cam = go.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = bg;
            cam.orthographic = true;
            cam.orthographicSize = orthoSize;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 1000f;
            cam.transform.position = new Vector3(0f, 0f, -10f);
            go.AddComponent<AudioListener>();
            return go;
        }

        static void CreateLight()
        {
            var go = new GameObject("Directional Light");
            go.AddComponent<Light>().type = LightType.Directional;
            go.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        static GameObject CreateEventSystem()
        {
            var go = new GameObject("EventSystem");
            go.AddComponent<UnityEngine.EventSystems.EventSystem>();
            go.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            return go;
        }

        static void CreateBackground()
        {
            float width = 20f;
            for (int i = 0; i < 2; i++)
            {
                var go = new GameObject($"Background{i + 1}");
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sortingOrder = -10;
                go.AddComponent<ScrollBackground>().width = width;
                go.transform.localScale = new Vector3(width, 12f, 1f);
                go.transform.position = new Vector3(i * width, 0f, 10f);
            }
        }

        static GameObject CreatePlayer()
        {
            var go = new GameObject("Player");
            go.tag = "Player";
            go.transform.position = new Vector3(0f, -1.5f, 0f);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 2;
            go.AddComponent<PlayerController>();

            var rb = go.AddComponent<Rigidbody2D>();
            rb.freezeRotation = true;

            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.8f, 1f);
            col.offset = new Vector2(0f, 0f);

            // ContinuousRoadBuilder 不再需要 roadPrefab —— 改为激活场景中预置的 Road_Invisible
            var builder = go.AddComponent<ContinuousRoadBuilder>();
            builder.buildInterval = 0.06f;
            builder.aheadRange = 4f;
            builder.wavePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Resources/Prefabs/SoundWave.prefab");

            var groundCheck = new GameObject("GroundCheck");
            groundCheck.transform.SetParent(go.transform, false);
            groundCheck.transform.localPosition = new Vector3(0f, -0.55f, 0f);

            var pc = go.GetComponent<PlayerController>();
            pc.groundCheck = groundCheck.transform;
            pc.groundLayer = LayerMask.GetMask("Ground");

            return go;
        }

        static GameObject CreateCanvas(string name)
        {
            var go = new GameObject(name);
            go.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return go;
        }

        static Text CreateText(string name, Transform parent, string text, float fontSize, Color color,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = anchoredPos;

            var tmp = go.AddComponent<Text>();
            tmp.text = text;
            tmp.fontSize = Mathf.RoundToInt(fontSize);
            tmp.color = color;
            tmp.alignment = TextAnchor.MiddleCenter;
            return tmp;
        }

        static Button CreateButton(string name, Transform parent, string text,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = anchoredPos;

            var img = go.AddComponent<Image>();
            img.color = new Color(0.2f, 0.6f, 0.9f);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;

            var txtGo = new GameObject("Text");
            txtGo.transform.SetParent(go.transform, false);
            var txtRect = txtGo.AddComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.offsetMin = Vector2.zero;
            txtRect.offsetMax = Vector2.zero;
            var tmp = txtGo.AddComponent<Text>();
            tmp.text = text;
            tmp.fontSize = Mathf.RoundToInt(size.y * 0.45f);
            tmp.alignment = TextAnchor.MiddleCenter;
            tmp.color = Color.white;

            return btn;
        }

        static Slider CreateSlider(string name, Transform parent,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = anchoredPos;

            var slider = go.AddComponent<Slider>();
            slider.interactable = false;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 0f;

            var bg = new GameObject("Background");
            bg.transform.SetParent(go.transform, false);
            var bgImg = bg.AddComponent<Image>();
            bgImg.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
            var bgRect = bg.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            slider.targetGraphic = bgImg;

            var fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(go.transform, false);
            var fillAreaRect = fillArea.AddComponent<RectTransform>();
            fillAreaRect.anchorMin = Vector2.zero;
            fillAreaRect.anchorMax = Vector2.one;
            fillAreaRect.offsetMin = Vector2.zero;
            fillAreaRect.offsetMax = Vector2.zero;

            var fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform, false);
            var fillImg = fill.AddComponent<Image>();
            fillImg.color = new Color(0.2f, 0.8f, 0.3f);
            var fillRect = fill.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            slider.fillRect = fillRect;

            return slider;
        }

        static GameObject CreatePanel(string name, Transform parent, Color color,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = anchoredPos;
            var img = go.AddComponent<Image>();
            img.color = color;
            return go;
        }

        static GameObject CreateImage(string name, Transform parent, Color color,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = anchoredPos;
            var img = go.AddComponent<Image>();
            img.color = color;
            return go;
        }
    }
}
