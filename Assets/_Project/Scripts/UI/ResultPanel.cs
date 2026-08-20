using UnityEngine;
using UnityEngine.UI;

namespace VoicePaveRunner
{
    public class ResultPanel : MonoBehaviour
    {
        public GameObject winPanel;
        public GameObject failPanel;
        public Text resultTitle;

        bool buttonsBound;

        void Awake()
        {
            BindButtons();
        }

        void BindButtons()
        {
            if (buttonsBound) return;
            buttonsBound = true;

            if (winPanel == null) winPanel = transform.Find("WinContent")?.gameObject;
            if (failPanel == null) failPanel = transform.Find("FailContent")?.gameObject;

            var winRestart = winPanel?.transform.Find("RestartButton")?.GetComponent<Button>();
            if (winRestart != null)
                winRestart.onClick.AddListener(() => App.I?.GameManager?.Restart());

            var winHome = winPanel?.transform.Find("HomeButton")?.GetComponent<Button>();
            if (winHome != null)
                winHome.onClick.AddListener(() => App.I?.GameManager?.ReturnToLevelSelect());

            var winNext = winPanel?.transform.Find("NextButton")?.GetComponent<Button>();
            if (winNext != null)
                winNext.onClick.AddListener(() => App.I?.GameManager?.NextLevel());

            var failRevive = failPanel?.transform.Find("ReviveButton")?.GetComponent<Button>();
            if (failRevive != null)
                failRevive.onClick.AddListener(() => App.I?.GameManager?.AwardRevive());

            var failRestart = failPanel?.transform.Find("RestartButton")?.GetComponent<Button>();
            if (failRestart != null)
                failRestart.onClick.AddListener(() => App.I?.GameManager?.Restart());

            var failHome = failPanel?.transform.Find("HomeButton")?.GetComponent<Button>();
            if (failHome != null)
                failHome.onClick.AddListener(() => App.I?.GameManager?.ReturnToLevelSelect());
        }

        public void Show(bool win, int stars)
        {
            BindButtons();

            gameObject.SetActive(true);
            if (winPanel != null) winPanel.SetActive(win);
            if (failPanel != null) failPanel.SetActive(!win);

            if (resultTitle != null)
                resultTitle.text = win ? "关卡通过" : "游戏失败";

            Transform starParent = win ? winPanel?.transform.Find("Stars") : null;
            if (starParent != null)
            {
                for (int i = 0; i < 3; i++)
                {
                    var star = starParent.GetChild(i)?.gameObject;
                    if (star != null) star.SetActive(i < stars);
                }
            }

            var nextBtn = winPanel?.transform.Find("NextButton")?.gameObject;
            if (nextBtn != null)
            {
                int current = App.I?.GameManager?.CurrentLevel ?? 1;
                nextBtn.SetActive(current < 10);
                var txt = nextBtn.GetComponentInChildren<Text>();
                if (txt != null) txt.text = current < 10 ? "下一关" : "返回选关";
            }
            AdvertisingSystem.ADShowPop();
        }
    }
}
