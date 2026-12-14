using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace StylizedPlatformer
{
    [Serializable]
    public class LevelResult
    {
        public int level;
        public string levelName;
        public bool victory;
        public int score;
        public int coins;
        public int totalCoins;
        public float time;
        public int stars;
    }

    /// <summary>
    /// Owns the run state: lives, coins, score, timer, checkpoints and scene flow.
    /// Persists across levels; one instance per session.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public const int MaxLives = 3;

        public static readonly string[] LevelTitles =
        {
            "Sunny Floating Meadows",
            "Meadow Heights",
            "Breezy Bluffs",
            "Sunset Canyon",
            "Ruined Ridge",
            "Ember Ruins",
            "Frost Peak",
            "Frozen Spires",
            "Night Sky Ascent",
            "Celestial Citadel"
        };

        public int CurrentLevel { get; private set; } = 1;
        public string CurrentLevelName { get; private set; } = LevelTitles[0];
        public int Lives { get; private set; } = MaxLives;
        public int Coins { get; private set; }
        public int TotalCoins { get; private set; }
        public int Score { get; private set; }
        public float Timer { get; private set; }
        public bool IsPlaying { get; private set; }
        public bool IsPaused { get; private set; }
        public LevelResult Result { get; private set; }

        public PlayerController Player { get; private set; }
        public Vector3 RespawnPoint { get; private set; } = Vector3.zero;
        public event Action StatsChanged;
        public event Action CheckpointReached;

        public static string SceneNameForLevel(int level) => "Level" + Mathf.Clamp(level, 1, 10).ToString("00");

        public static GameManager EnsureInstance()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("Game Manager");
            return go.AddComponent<GameManager>();
        }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Time.timeScale = 1f;
            Application.targetFrameRate = 120;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void Update()
        {
            if (IsPlaying && !IsPaused)
                Timer += Time.unscaledDeltaTime;
        }

        public void BeginLevel(int level, string title, PlayerController player, Vector3 spawn)
        {
            CurrentLevel = Mathf.Clamp(level, 1, 10);
            CurrentLevelName = string.IsNullOrEmpty(title) ? LevelTitles[CurrentLevel - 1] : title;
            Lives = MaxLives;
            Coins = 0;
            Score = 0;
            Timer = 0f;
            IsPlaying = true;
            IsPaused = false;
            Time.timeScale = 1f;
            Player = player;
            RespawnPoint = spawn;

            TotalCoins = UnityEngine.Object.FindObjectsByType<CoinCollectible>(FindObjectsSortMode.None).Length;
            if (TotalCoins == 0) TotalCoins = 1;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            AudioManager.EnsureInstance().PlayMusic();
            StatsChanged?.Invoke();
        }

        public void RegisterPlayer(PlayerController player)
        {
            Player = player;
        }

        public void AddCoin(bool bonus)
        {
            Coins++;
            AddScore(bonus ? 50 : 10);
            if (Coins > TotalCoins) TotalCoins = Coins;
            StatsChanged?.Invoke();
        }

        public void AddScore(int amount)
        {
            Score += amount;
            StatsChanged?.Invoke();
        }

        public void SetCheckpoint(Vector3 position)
        {
            RespawnPoint = position;
            Score += 25;
            CheckpointReached?.Invoke();
            StatsChanged?.Invoke();
        }

        public void OnPlayerHit()
        {
            if (!IsPlaying) return;
            Lives--;
            StatsChanged?.Invoke();
            if (Lives <= 0)
            {
                Lives = 0;
                FailLevel();
            }
        }

        public void OnPlayerFell()
        {
            if (!IsPlaying) return;
            Lives--;
            StatsChanged?.Invoke();
            if (Lives <= 0)
            {
                Lives = 0;
                FailLevel();
            }
        }

        public void CompleteLevel()
        {
            if (!IsPlaying) return;
            IsPlaying = false;
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            int level = CurrentLevel;
            int total = Mathf.Max(TotalCoins, Coins);
            int stars = 1;
            if (total > 0 && Coins >= Mathf.CeilToInt(total * 0.6f)) stars = 2;
            if (total > 0 && Coins >= total) stars = 3;

            SaveBest(level, Timer, Score, Coins, total);
            int unlocked = PlayerPrefs.GetInt("progress.unlocked", 1);
            if (level >= unlocked) PlayerPrefs.SetInt("progress.unlocked", Mathf.Min(10, level + 1));
            PlayerPrefs.SetInt("progress.lastLevel", level);
            PlayerPrefs.SetInt("progress.lastVictory", 1);
            PlayerPrefs.Save();

            Result = new LevelResult
            {
                level = level,
                levelName = CurrentLevelName,
                victory = true,
                score = Score,
                coins = Coins,
                totalCoins = total,
                time = Timer,
                stars = stars
            };

            AudioManager.EnsureInstance().PlaySfx("win");
            SceneManager.LoadScene("GameOverWin");
        }

        public void FailLevel()
        {
            if (!IsPlaying) return;
            IsPlaying = false;
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            PlayerPrefs.SetInt("progress.lastLevel", CurrentLevel);
            PlayerPrefs.SetInt("progress.lastVictory", 0);
            PlayerPrefs.Save();

            Result = new LevelResult
            {
                level = CurrentLevel,
                levelName = CurrentLevelName,
                victory = false,
                score = Score,
                coins = Coins,
                totalCoins = Mathf.Max(TotalCoins, Coins),
                time = Timer,
                stars = 0
            };

            AudioManager.EnsureInstance().PlaySfx("gameover");
            SceneManager.LoadScene("GameOverWin");
        }

        public void RestartLevel()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            SceneManager.LoadScene(SceneNameForLevel(CurrentLevel));
        }

        public void LoadLevel(int level)
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            SceneManager.LoadScene(SceneNameForLevel(level));
        }

        public void NextLevel()
        {
            if (CurrentLevel >= 10)
            {
                ReturnToMainMenu();
                return;
            }
            LoadLevel(CurrentLevel + 1);
        }

        public void SetPaused(bool paused)
        {
            if (!IsPlaying) return;
            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = paused;
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene("MainMenu");
        }

        public void StartNewGame()
        {
            LoadLevel(1);
        }

        public void ContinueGame()
        {
            int level = Mathf.Clamp(PlayerPrefs.GetInt("progress.unlocked", 1), 1, 10);
            LoadLevel(level);
        }

        public static int UnlockedLevel => Mathf.Clamp(PlayerPrefs.GetInt("progress.unlocked", 1), 1, 10);
        public static bool IsUnlocked(int level) => level <= UnlockedLevel;
        public static int LastPlayedLevel => Mathf.Clamp(PlayerPrefs.GetInt("progress.lastLevel", 1), 1, 10);

        public static float BestTime(int level) => PlayerPrefs.GetFloat("progress.best.time." + level, 0f);
        public static int BestScore(int level) => PlayerPrefs.GetInt("progress.best.score." + level, 0);
        public static int BestCoins(int level) => PlayerPrefs.GetInt("progress.best.coins." + level, 0);
        public static int BestTotalCoins(int level) => PlayerPrefs.GetInt("progress.best.total." + level, 0);
        public static bool HasCompleted(int level) => BestTime(level) > 0f;

        public static int StarsFor(int level)
        {
            if (!HasCompleted(level)) return 0;
            int total = Mathf.Max(BestTotalCoins(level), BestCoins(level));
            int coins = BestCoins(level);
            if (total > 0 && coins >= total) return 3;
            if (total > 0 && coins >= Mathf.CeilToInt(total * 0.6f)) return 2;
            return 1;
        }

        static void SaveBest(int level, float time, int score, int coins, int total)
        {
            float prev = PlayerPrefs.GetFloat("progress.best.time." + level, 0f);
            if (prev <= 0f || time < prev)
                PlayerPrefs.SetFloat("progress.best.time." + level, time);
            if (score > PlayerPrefs.GetInt("progress.best.score." + level, 0))
                PlayerPrefs.SetInt("progress.best.score." + level, score);
            if (coins > PlayerPrefs.GetInt("progress.best.coins." + level, 0))
                PlayerPrefs.SetInt("progress.best.coins." + level, coins);
            if (total > PlayerPrefs.GetInt("progress.best.total." + level, 0))
                PlayerPrefs.SetInt("progress.best.total." + level, total);
        }

        public static string FormatTime(float seconds)
        {
            if (seconds <= 0f) return "--:--";
            int m = Mathf.FloorToInt(seconds / 60f);
            float s = seconds - m * 60f;
            return m + ":" + s.ToString("00.00");
        }
    }
}
