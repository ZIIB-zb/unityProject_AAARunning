using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace VoicePaveRunner
{
    public class GameManager : MonoBehaviour
    {
        public enum GameState { Menu, Playing, Paused, GameOver, LevelComplete }

        public static int SelectedLevel { get; set; } = 1;

        [Range(0f, 1f)] public float gameplayBGMVolume = 0.25f;

        GameState _state = GameState.Menu;
        public GameState State
        {
            get => _state;
            private set
            {
                _state = value;
                App.I?.AudioManager?.SetBGMVolume(_state == GameState.Playing ? gameplayBGMVolume : 1f);
            }
        }
        public int CurrentLevel { get; set; } = 1;
        public int Score { get; private set; }
        public int Combo { get; private set; }
        public float ComboTimer { get; private set; }
        public float RunSpeedMultiplier => 1f + Mathf.Min(Combo * 0.05f, 0.3f);

        public event Action<bool> OnPause;

        public CameraController CameraController { get; private set; }
        public HUD HUD { get; private set; }
        public ResultPanel ResultPanel { get; private set; }

        public float LevelLength { get; set; } = 200f;
        public float BaseRunSpeed { get; set; } = 3.55f;
        public float ScrollSpeed { get; set; } = 2.75f;

        public bool HasCheckpoint { get; private set; }
        public Vector3 LastCheckpointPlayerPos { get; private set; }
        public float LastCheckpointCameraX { get; private set; }

        public void SetCheckpoint(Vector3 playerPos, float cameraX)
        {
            HasCheckpoint = true;
            LastCheckpointPlayerPos = playerPos;
            LastCheckpointCameraX = cameraX;
        }

        public void ClearCheckpoint()
        {
            HasCheckpoint = false;
        }

        void Awake()
        {
            CurrentLevel = SelectedLevel;
            Time.timeScale = 1f;
        }

        void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        void Start()
        {
            FindSceneReferences();

            var player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                player.baseRunSpeed = BaseRunSpeed;
                if (CameraController != null) CameraController.SetPlayer(player.transform);
            }

            if (CameraController != null) CameraController.scrollSpeed = ScrollSpeed;

            State = GameState.Playing;
            Score = 0;
            Combo = 0;
            HUD?.SetLevel(CurrentLevel);
        }

        void Update()
        {
            if (State == GameState.Playing && ComboTimer > 0f)
            {
                ComboTimer -= Time.deltaTime;
                if (ComboTimer <= 0f)
                {
                    Combo = 0;
                    HUD?.SetCombo(0);
                }
            }
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            FindSceneReferences();

            var player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                player.baseRunSpeed = BaseRunSpeed;
                if (CameraController != null) CameraController.SetPlayer(player.transform);
            }

            if (CameraController != null) CameraController.scrollSpeed = ScrollSpeed;

            if (scene.name == "GamePlay")
            {
                State = GameState.Playing;
                Score = 0;
                Combo = 0;
                ComboTimer = 0f;
            }

            HUD?.SetLevel(CurrentLevel);
        }

        void FindSceneReferences()
        {
            CameraController = FindObjectOfType<CameraController>();
            HUD = FindObjectOfType<HUD>();
            ResultPanel = GameObject.Find("Canvas")?.transform.Find("ResultPanel")?.GetComponent<ResultPanel>();
        }

        public void Pause(bool pause)
        {
            if (State != GameState.Playing && State != GameState.Paused) return;
            State = pause ? GameState.Paused : GameState.Playing;
            Time.timeScale = pause ? 0f : 1f;
            OnPause?.Invoke(pause);
            if (pause)
            {
                AdvertisingSystem.ADShowPop();
            }

        }

        public void Restart()
        {
            Time.timeScale = 1f;
            SceneLoader.Load("GamePlay");
        }

        public void NextLevel()
        {
            if (CurrentLevel < 10)
            {
                SelectedLevel = CurrentLevel + 1;
                SceneLoader.Load("GamePlay");
            }
            else
            {
                ReturnToLevelSelect();
            }
            AdvertisingSystem.ADShowPop();
        }

        public void ReturnToMenu()
        {
            Time.timeScale = 1f;
            SceneLoader.Load("MainMenu");
            AdvertisingSystem.ADShowNative();
        }

        public void ReturnToLevelSelect()
        {
            Time.timeScale = 1f;
            SceneLoader.Load("LevelSelect");
            AdvertisingSystem.ADShowNative();
        }

        public void Revive()
        {
            if (State != GameState.GameOver) return;

            Time.timeScale = 1f;
            State = GameState.Playing;
            ResultPanel?.gameObject?.SetActive(false);

            var player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                player.Revive();
                var cam = CameraController;
                if (cam != null)
                {
                    if (HasCheckpoint)
                    {
                        player.transform.position = LastCheckpointPlayerPos;
                        cam.transform.position = new Vector3(
                            LastCheckpointCameraX,
                            cam.transform.position.y,
                            cam.transform.position.z);
                    }
                    else
                    {
                        player.transform.position = cam.SafeSpawnPosition(0f);
                    }

                    float respawnX = player.transform.position.x;
                    var springBoards = FindObjectsOfType<SpringBoard>();
                    foreach (var sb in springBoards)
                    {
                        if (sb.transform.position.x >= respawnX - 0.1f)
                            sb.ResetState();
                    }

                    cam.SetPlayer(player.transform);
                }
            }
        }

        public void OnPlayerDeath()
        {
            if (State == GameState.GameOver || State == GameState.LevelComplete) return;
            State = GameState.GameOver;
            Time.timeScale = 0f;
            if (ResultPanel == null) FindSceneReferences();
            App.I.AudioManager.PlaySFX(SFXType.Fail);
            ResultPanel?.Show(false, 0);
        }

        public void OnLevelComplete()
        {
            if (State != GameState.Playing) return;
            State = GameState.LevelComplete;
            int stars = CalculateStars();
            SaveSystem.SetStars(CurrentLevel, stars);
            if (CurrentLevel < 10)
                SaveSystem.UnlockLevel(CurrentLevel + 1);
            Time.timeScale = 0f;
            if (ResultPanel == null) FindSceneReferences();
            App.I.AudioManager.PlaySFX(SFXType.Win);
            ResultPanel?.Show(true, stars);
        }

        public void AddScore(int amount)
        {
            Score += amount;
            HUD?.SetScore(Score);
        }

        public void AddCombo()
        {
            Combo++;
            ComboTimer = 2f;
            AddScore(50 * Combo);
            HUD?.SetCombo(Combo);
        }

        int CalculateStars()
        {
            return 1;
        }

        public void AwardRevive()
        {
            AdvertisingSystem.ADShowAward("Revive");
           // Revive();
        }
    }
}
