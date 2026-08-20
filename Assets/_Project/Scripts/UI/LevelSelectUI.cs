using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace VoicePaveRunner
{
    public class LevelSelectUI : MonoBehaviour
    {
        public Transform gridParent;
        public GameObject buttonPrefab;

        public static int AdUnlockTargetLevel { get; set; }

        Dictionary<int, GameObject> levelButtons = new Dictionary<int, GameObject>();

        void Start()
        {
            if (gridParent == null)
                gridParent = GameObject.Find("LevelGrid")?.transform;
            if (buttonPrefab == null)
                buttonPrefab = Resources.Load<GameObject>("Prefabs/UI/Button_Level");

            var backBtn = GameObject.Find("BackButton")?.GetComponent<Button>();
            if (backBtn != null)
                backBtn.onClick.AddListener(() => {
                    SceneLoader.Load("MainMenu");
                    AdvertisingSystem.ADShowPop(); 
                });

            BuildGrid();
        }

        void BuildGrid()
        {
            if (gridParent == null || buttonPrefab == null) return;

            levelButtons.Clear();

            for (int i = 1; i <= 10; i++)
            {
                var go = Instantiate(buttonPrefab, gridParent);
                var btn = go.GetComponent<Button>();
                int level = i;
                var txt = go.GetComponentInChildren<Text>();
                if (txt != null) txt.text = level.ToString();

                bool isUnlocked = SaveSystem.IsLevelUnlocked(level);
                btn.interactable = true;

                var lockIcon = go.transform.Find("LockIcon")?.gameObject;
                if (lockIcon != null) lockIcon.SetActive(!isUnlocked);

                int stars = SaveSystem.GetStars(level);
                Transform starParent = go.transform.Find("Stars");
                if (starParent != null)
                {
                    for (int s = 0; s < 3; s++)
                    {
                        var star = starParent.GetChild(s)?.gameObject;
                        if (star != null) star.SetActive(s < stars);
                    }
                }

                levelButtons[level] = go;

                btn.onClick.AddListener(() =>
                {
                    App.I?.AudioManager?.PlaySFX(SFXType.Click);
                    if (SaveSystem.IsLevelUnlocked(level))
                    {
                        GameManager.SelectedLevel = level;
                        SceneLoader.Load("GamePlay");
                        AdvertisingSystem.ADShowPop();
                    }
                    else
                    {
                        AdUnlockTargetLevel = level;
                        AdvertisingSystem.ADShowAward("UnLockLevel");
                       // UnLockLevel();
                    }
                });
            }
        }
        public void UnLockLevel()
        {
            int level = LevelSelectUI.AdUnlockTargetLevel;
            LevelSelectUI.AdUnlockTargetLevel = 0;
            if (level <= 0) return;

            SaveSystem.UnlockLevel(level);
            Refresh();
        }

        public void Refresh()
        {
            foreach (var kvp in levelButtons)
            {
                int level = kvp.Key;
                GameObject go = kvp.Value;
                if (go == null) continue;

                bool isUnlocked = SaveSystem.IsLevelUnlocked(level);

                var lockIcon = go.transform.Find("LockIcon")?.gameObject;
                if (lockIcon != null) lockIcon.SetActive(!isUnlocked);
            }
        }
    }
}
