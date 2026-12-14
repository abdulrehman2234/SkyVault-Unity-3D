using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace StylizedPlatformer
{
    /// <summary>Victory / game-over screen with final stats and navigation buttons.</summary>
    public class GameOverUI : MonoBehaviour
    {
        Canvas canvas;

        void Awake()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SettingsManager.EnsureInstance();
            AudioManager.EnsureInstance();

            var gm = GameManager.Instance;
            var result = gm != null ? gm.Result : null;
            if (result == null)
            {
                result = new LevelResult
                {
                    level = GameManager.LastPlayedLevel,
                    levelName = GameManager.LevelTitles[GameManager.LastPlayedLevel - 1],
                    victory = PlayerPrefs.GetInt("progress.lastVictory", 0) == 1,
                    score = PlayerPrefs.GetInt("progress.best.score." + GameManager.LastPlayedLevel, 0),
                    coins = PlayerPrefs.GetInt("progress.best.coins." + GameManager.LastPlayedLevel, 0),
                    totalCoins = PlayerPrefs.GetInt("progress.best.total." + GameManager.LastPlayedLevel, 0),
                    time = GameManager.BestTime(GameManager.LastPlayedLevel),
                    stars = GameManager.StarsFor(GameManager.LastPlayedLevel)
                };
            }

            if (result.victory) AudioManager.EnsureInstance().PlaySfx("win", 0.8f);
            Build(result);
            if (result.victory) StartCoroutine(Celebrate());
        }

        void Build(LevelResult result)
        {
            canvas = RuntimeUI.CreateCanvas("End Canvas", 5);
            var root = canvas.transform;

            var vignette = RuntimeUI.FullscreenImage(root, "Vignette", new Color(0.02f, 0.04f, 0.09f, 0.55f));
            vignette.raycastTarget = false;

            var card = RuntimeUI.Image(root, "Card", RuntimeUI.PanelSprite(),
                new Color(0.04f, 0.09f, 0.17f, 0.92f), Vector2.zero, new Vector2(980f, 820f), true);

            string title = result.victory ? (result.level >= 10 ? "ADVENTURE COMPLETE" : "VICTORY!") : "GAME OVER";
            Color titleColor = result.victory ? RuntimeUI.Accent : new Color(1f, 0.38f, 0.32f);
            RuntimeUI.Label(card.transform, title, result.level >= 10 ? 70 : 84, titleColor, TextAnchor.MiddleCenter,
                new Vector2(0f, 300f), new Vector2(900f, 110f), true);

            RuntimeUI.Label(card.transform, "LEVEL " + result.level.ToString("00") + "  •  " + result.levelName,
                24, RuntimeUI.Muted, TextAnchor.MiddleCenter, new Vector2(0f, 240f), new Vector2(800f, 40f), true);

            if (result.victory)
            {
                for (int i = 0; i < 3; i++)
                {
                    var star = RuntimeUI.Image(card.transform, "Star " + i, RuntimeUI.LoadSprite("star"),
                        i < result.stars ? new Color(1f, 0.82f, 0.2f) : new Color(0.3f, 0.35f, 0.42f),
                        new Vector2(-70f + i * 70f, 172f), new Vector2(56f, 56f));
                }
            }

            var stats = RuntimeUI.Image(card.transform, "Stats", RuntimeUI.LoadSprite("button_rectangle_depth_flat"),
                new Color(0.03f, 0.07f, 0.13f, 0.95f), new Vector2(0f, 32f), new Vector2(760f, 210f));
            AddStat(stats.transform, "SCORE", result.score.ToString("N0"), -250f);
            AddStat(stats.transform, "COINS", result.coins + " / " + Mathf.Max(result.totalCoins, result.coins), 0f);
            AddStat(stats.transform, "TIME", GameManager.FormatTime(result.time), 250f);

            if (result.victory && result.level >= 10)
            {
                RuntimeUI.Label(card.transform, "All 10 levels conquered — the skyline is yours!",
                    22, RuntimeUI.AccentSoft, TextAnchor.MiddleCenter, new Vector2(0f, -108f), new Vector2(820f, 40f), true);
            }

            float buttonY = -190f;
            if (result.victory)
            {
                if (result.level < 10)
                {
                    RuntimeUI.Button(card.transform, "NEXT LEVEL", new Vector2(-240f, buttonY), new Vector2(300f, 72f),
                        () => GameManager.EnsureInstance().LoadLevel(result.level + 1), RuntimeUI.Accent, 28);
                }
                else
                {
                    RuntimeUI.Button(card.transform, "PLAY AGAIN", new Vector2(-240f, buttonY), new Vector2(300f, 72f),
                        () => GameManager.EnsureInstance().LoadLevel(1), RuntimeUI.Accent, 28);
                }
                RuntimeUI.Button(card.transform, "RETRY", new Vector2(90f, buttonY), new Vector2(240f, 72f),
                    () => GameManager.EnsureInstance().LoadLevel(result.level), RuntimeUI.PanelLight, 28);
                RuntimeUI.Button(card.transform, "MAIN MENU", new Vector2(360f, buttonY), new Vector2(240f, 72f),
                    () => GameManager.EnsureInstance().ReturnToMainMenu(), RuntimeUI.Panel, 24);
            }
            else
            {
                RuntimeUI.Button(card.transform, "RETRY LEVEL", new Vector2(-160f, buttonY), new Vector2(340f, 72f),
                    () => GameManager.EnsureInstance().LoadLevel(result.level), RuntimeUI.Accent, 28);
                RuntimeUI.Button(card.transform, "MAIN MENU", new Vector2(230f, buttonY), new Vector2(300f, 72f),
                    () => GameManager.EnsureInstance().ReturnToMainMenu(), RuntimeUI.Panel, 26);
            }

            RuntimeUI.Label(card.transform, "Tip: collect every coin for 3 stars", 18, RuntimeUI.Muted,
                TextAnchor.MiddleCenter, new Vector2(0f, -300f), new Vector2(700f, 30f));
        }

        static void AddStat(Transform parent, string label, string value, float x)
        {
            RuntimeUI.Label(parent, label, 20, RuntimeUI.Muted, TextAnchor.MiddleCenter,
                new Vector2(x, 52f), new Vector2(220f, 30f), true);
            RuntimeUI.Label(parent, value, 42, RuntimeUI.TextColor, TextAnchor.MiddleCenter,
                new Vector2(x, -12f), new Vector2(230f, 64f), true);
        }

        IEnumerator Celebrate()
        {
            Camera cam = Camera.main;
            for (int i = 0; i < 8; i++)
            {
                Vector3 center = cam != null
                    ? cam.transform.position + cam.transform.forward * 8f + Random.insideUnitSphere * 4f
                    : new Vector3(0f, 6f, 8f);
                Color c = Color.HSVToRGB(Random.value, 0.7f, 1f);
                Effects.CreateBurst(center, c, 26, 9f, 0.22f, 1.4f, 0.2f);
                yield return new WaitForSecondsRealtime(0.22f);
            }
        }
    }
}
