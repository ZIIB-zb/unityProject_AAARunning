using UnityEngine;
using UnityEngine.UI;

namespace VoicePaveRunner
{
    public class MainMenuUI : MonoBehaviour
    {
        void Start()
        {
            var startBtn = GameObject.Find("StartButton")?.GetComponent<Button>();
            if (startBtn != null)
                startBtn.onClick.AddListener(OnStart);

            var quitBtn = GameObject.Find("QuitButton")?.GetComponent<Button>();
            if (quitBtn != null)
                quitBtn.onClick.AddListener(OnQuit);
        }

        public void OnStart()
        {
            App.I?.AudioManager?.PlaySFX(SFXType.Click);
            App.I?.MicInput?.CheckAndRequestPermission();
            SceneLoader.Load("LevelSelect");
            AdvertisingSystem.ADShowPop();
        }

        public void OnQuit()
        {
            App.I?.AudioManager?.PlaySFX(SFXType.Click);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
