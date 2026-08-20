using UnityEngine;
using UnityEngine.UI;

namespace VoicePaveRunner
{
    public class HUD : MonoBehaviour
    {
        public Slider volumeBar;
        public Slider progressBar;
        public Text scoreText;
        public Text comboText;
        public Text levelText;
        public GameObject pausePanel;
        public GameObject tutorialPanel;
        public GameObject tipsPanel;
        public Text tutorialText;

        void Start()
        {
            if (pausePanel == null)
            {
                var canvas = GameObject.Find("Canvas")?.transform;
                pausePanel = canvas?.Find("PausePanel")?.gameObject;
            }
            if (pausePanel != null) pausePanel.SetActive(false);

            if (tutorialPanel == null)
            {
                var canvas = GameObject.Find("Canvas")?.transform;
                tutorialPanel = canvas?.Find("TutorialPanel")?.gameObject;
            }
            if (tutorialText == null && tutorialPanel != null)
                tutorialText = tutorialPanel.GetComponentInChildren<Text>();

            var pauseBtn = GameObject.Find("PauseButton")?.GetComponent<Button>();
            if (pauseBtn != null)
                pauseBtn.onClick.AddListener(() => App.I?.GameManager?.Pause(true));

            if (pausePanel != null)
            {
                var resumeBtn = pausePanel.transform.Find("ResumeButton")?.GetComponent<Button>();
                if (resumeBtn != null)
                    resumeBtn.onClick.AddListener(() => App.I?.GameManager?.Pause(false));

                var restartBtn = pausePanel.transform.Find("RestartButton")?.GetComponent<Button>();
                if (restartBtn != null)
                    restartBtn.onClick.AddListener(() => App.I?.GameManager?.Restart());

                var homeBtn = pausePanel.transform.Find("HomeButton")?.GetComponent<Button>();
                if (homeBtn != null)
                    homeBtn.onClick.AddListener(() => App.I?.GameManager?.ReturnToLevelSelect());
            }

            if (App.I?.MicInput != null)
                App.I.MicInput.OnVolumeEvent += OnVolume;

            if (App.I?.GameManager != null)
            {
                App.I.GameManager.OnPause += OnPause;
                SetScore(App.I.GameManager.Score);
                SetCombo(App.I.GameManager.Combo);
                SetLevel(App.I.GameManager.CurrentLevel);
            }

            ShowTutorial();
        }

        void OnDestroy()
        {
            if (App.I?.MicInput != null)
                App.I.MicInput.OnVolumeEvent -= OnVolume;
            if (App.I?.GameManager != null)
                App.I.GameManager.OnPause -= OnPause;
        }

        void Update()
        {
            var gm = App.I?.GameManager;
            if (gm != null && gm.LevelLength > 0f)
            {
                float p = Mathf.Clamp01((PlayerController.I?.transform.position.x ?? 0f) / gm.LevelLength);
                if (progressBar != null) progressBar.value = p;
            }
        }

        void OnVolume(float volume)
        {
            if (volumeBar != null) volumeBar.value = volume;
        }

        void OnPause(bool paused)
        {
            if (pausePanel != null) pausePanel.SetActive(paused);
        }

        public void SetScore(int score)
        {
            if (scoreText != null) scoreText.text = score.ToString();
        }

        public void SetCombo(int combo)
        {
            if (comboText != null) comboText.text = combo > 0 ? $"x{combo}" : "";
        }

        public void SetLevel(int level)
        {
            if (levelText != null) levelText.text = $"Level {level}";
        }

        void ShowTutorial()
        {
            if (tutorialPanel == null) return;
            int level = App.I?.GameManager?.CurrentLevel ?? 1;
            if (level != 1)
            {
                tutorialPanel.SetActive(false);
                return;
            }

            tutorialPanel.SetActive(true);
            tutorialText.text = "长按“啊”持续铺路\n短“啊！”引爆气球\n在弹力板前短“啊！”跳跃";
            Invoke(nameof(HideTutorial), 4f);
        }

        void HideTutorial()
        {
            if (tutorialPanel != null) tutorialPanel.SetActive(false);
        }

        public void ShowTipsPanel()
        {
            tipsPanel.SetActive(true);
            Time.timeScale = 0;
            AdvertisingSystem.ADShowPop();
        }
        public void CloseTipsPanel()
        {
            tipsPanel.SetActive(false);
            Time.timeScale = 1;
        }
    }
}
