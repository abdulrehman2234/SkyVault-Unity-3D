using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace StylizedPlatformer
{
    /// <summary>
    /// Builds the in-game HUD, pause menu and options overlay at runtime and keeps
    /// them in sync with the GameManager / player.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        Canvas canvas;
        GameObject pauseRoot;
        GameObject optionsRoot;
        Text levelText, levelNameText, timerText, coinText, scoreText, staminaText, livesText;
        Image staminaFill, damageImage, fadeImage;
        CanvasGroup toastGroup;
        Text toastText;
        readonly List<Image> lifePips = new List<Image>();
        RectTransform coinIcon;

        PlayerController player;
        float damageAlpha;
        Coroutine fadeRoutine;
        Coroutine toastRoutine;
        Coroutine coinRoutine;
        float lastStamina = -1f;

        public static UIManager EnsureInstance()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("UI Manager");
            return go.AddComponent<UIManager>();
        }

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            Build();
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void Start()
        {
            player = GameManager.Instance != null ? GameManager.Instance.Player : null;
            if (player == null) player = FindFirstObjectByType<PlayerController>();
            RefreshStatic();
        }

        void Build()
        {
            canvas = RuntimeUI.CreateCanvas("HUD Canvas", 10);
            var root = canvas.transform;

            // ---------------------------------------------------------- top left
            var levelPanel = RuntimeUI.Image(root, "Level Panel", RuntimeUI.PanelSprite(),
                RuntimeUI.Panel, Vector2.zero, new Vector2(480f, 118f), false);
            var levelRt = levelPanel.rectTransform;
            levelRt.anchorMin = levelRt.anchorMax = new Vector2(0f, 1f);
            levelRt.pivot = new Vector2(0f, 1f);
            levelRt.anchoredPosition = new Vector2(34f, -30f);

            levelText = RuntimeUI.Label(levelPanel.transform, "LEVEL 01", 34, RuntimeUI.Accent, TextAnchor.UpperLeft,
                new Vector2(-208f, -22f), new Vector2(430f, 44f), true);
            PlaceTopLeft(levelText.rectTransform, new Vector2(20f, -18f), new Vector2(430f, 44f));

            levelNameText = RuntimeUI.Label(levelPanel.transform, "Sunny Floating Meadows", 22, RuntimeUI.Muted,
                TextAnchor.UpperLeft, Vector2.zero, new Vector2(430f, 34f));
            PlaceTopLeft(levelNameText.rectTransform, new Vector2(20f, -58f), new Vector2(430f, 34f));

            timerText = RuntimeUI.Label(levelPanel.transform, "0:00.00", 26, RuntimeUI.TextColor, TextAnchor.UpperRight,
                Vector2.zero, new Vector2(430f, 34f), true);
            PlaceTopLeft(timerText.rectTransform, new Vector2(20f, -92f), new Vector2(430f, 34f));

            // ---------------------------------------------------------- top right
            var statsPanel = RuntimeUI.Image(root, "Stats Panel", RuntimeUI.PanelSprite(),
                RuntimeUI.Panel, Vector2.zero, new Vector2(470f, 202f), false);
            var statsRt = statsPanel.rectTransform;
            statsRt.anchorMin = statsRt.anchorMax = new Vector2(1f, 1f);
            statsRt.pivot = new Vector2(1f, 1f);
            statsRt.anchoredPosition = new Vector2(-34f, -30f);

            livesText = RuntimeUI.Label(statsPanel.transform, "LIVES", 20, RuntimeUI.Muted, TextAnchor.UpperLeft,
                Vector2.zero, new Vector2(120f, 30f));
            PlaceTopLeft(livesText.rectTransform, new Vector2(22f, -18f), new Vector2(120f, 30f));

            for (int i = 0; i < GameManager.MaxLives; i++)
            {
                var pip = RuntimeUI.Image(statsPanel.transform, "Life " + i,
                    RuntimeUI.HeartSprite(), new Color(1f, 0.33f, 0.38f), Vector2.zero, new Vector2(34f, 32f));
                PlaceTopLeft(pip.rectTransform, new Vector2(22f + i * 42f, -46f), new Vector2(34f, 34f));
                lifePips.Add(pip);
            }

            var coinIconImage = RuntimeUI.Image(statsPanel.transform, "Coin Icon", RuntimeUI.LoadSprite("star"),
                new Color(1f, 0.82f, 0.2f), Vector2.zero, new Vector2(42f, 42f));
            PlaceTopLeft(coinIconImage.rectTransform, new Vector2(20f, -92f), new Vector2(42f, 42f));
            coinIcon = coinIconImage.rectTransform;

            coinText = RuntimeUI.Label(statsPanel.transform, "0 / 0", 30, RuntimeUI.TextColor, TextAnchor.MiddleLeft,
                Vector2.zero, new Vector2(250f, 42f), true);
            PlaceTopLeft(coinText.rectTransform, new Vector2(72f, -92f), new Vector2(250f, 42f));

            scoreText = RuntimeUI.Label(statsPanel.transform, "SCORE 0", 26, RuntimeUI.AccentSoft, TextAnchor.UpperRight,
                Vector2.zero, new Vector2(260f, 40f), true);
            PlaceTopLeft(scoreText.rectTransform, new Vector2(180f, -146f), new Vector2(260f, 40f));

            // ---------------------------------------------------------- stamina
            var staminaPanel = RuntimeUI.Image(root, "Stamina Panel", RuntimeUI.PanelSprite(),
                new Color(0.06f, 0.12f, 0.22f, 0.9f), Vector2.zero, new Vector2(470f, 76f));
            var staminaRt = staminaPanel.rectTransform;
            staminaRt.anchorMin = staminaRt.anchorMax = new Vector2(0f, 0f);
            staminaRt.pivot = new Vector2(0f, 0f);
            staminaRt.anchoredPosition = new Vector2(34f, 30f);

            staminaText = RuntimeUI.Label(staminaPanel.transform, "STAMINA", 18, RuntimeUI.Muted, TextAnchor.UpperLeft,
                Vector2.zero, new Vector2(180f, 26f), true);
            PlaceTopLeft(staminaText.rectTransform, new Vector2(18f, -10f), new Vector2(180f, 26f));

            var barBg = RuntimeUI.Image(staminaPanel.transform, "Bar BG", RuntimeUI.LoadSprite("button_rectangle_flat"),
                new Color(0.03f, 0.06f, 0.1f, 1f), Vector2.zero, new Vector2(438f, 26f));
            PlaceTopLeft(barBg.rectTransform, new Vector2(18f, -38f), new Vector2(438f, 26f));

            staminaFill = RuntimeUI.Image(barBg.transform, "Bar Fill", RuntimeUI.LoadSprite("button_rectangle_flat"),
                new Color(0.3f, 0.95f, 0.75f, 1f), Vector2.zero, new Vector2(438f, 26f));
            var fillRt = staminaFill.rectTransform;
            fillRt.anchorMin = new Vector2(0f, 0f);
            fillRt.anchorMax = new Vector2(1f, 1f);
            fillRt.pivot = new Vector2(0.5f, 0.5f);
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            staminaFill.type = Image.Type.Filled;
            staminaFill.fillMethod = Image.FillMethod.Horizontal;
            staminaFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            staminaFill.fillAmount = 1f;

            // ---------------------------------------------------------- toast
            var toast = new GameObject("Toast", typeof(RectTransform), typeof(CanvasGroup));
            toast.transform.SetParent(root, false);
            var toastRt = RuntimeUI.Place(RuntimeUI.Rect(toast), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0f, 250f), new Vector2(900f, 90f));
            toastGroup = toast.GetComponent<CanvasGroup>();
            toastGroup.alpha = 0f;
            toastText = RuntimeUI.Label(toast.transform, "", 34, RuntimeUI.Accent, TextAnchor.MiddleCenter,
                Vector2.zero, new Vector2(900f, 90f), true);
            RuntimeUI.Stretch(toastText.rectTransform);

            // ---------------------------------------------------------- screen fx
            damageImage = RuntimeUI.FullscreenImage(root, "Damage Flash", new Color(0.9f, 0.12f, 0.08f, 0f));
            fadeImage = RuntimeUI.FullscreenImage(root, "Fade", new Color(0f, 0f, 0f, 0f));

            BuildPauseMenu(root);
        }

        void BuildPauseMenu(Transform root)
        {
            pauseRoot = new GameObject("Pause Menu", typeof(RectTransform));
            pauseRoot.transform.SetParent(root, false);
            RuntimeUI.Stretch(RuntimeUI.Rect(pauseRoot));

            var dim = RuntimeUI.FullscreenImage(pauseRoot.transform, "Dim", new Color(0.01f, 0.03f, 0.07f, 0.82f));
            dim.raycastTarget = true;

            var card = RuntimeUI.Image(pauseRoot.transform, "Card", RuntimeUI.PanelSprite(),
                RuntimeUI.Panel, Vector2.zero, new Vector2(660f, 660f), true);
            var cardRt = card.rectTransform;

            RuntimeUI.Label(card.transform, "PAUSED", 62, RuntimeUI.Accent, TextAnchor.MiddleCenter,
                new Vector2(0f, 245f), new Vector2(500f, 90f), true);
            RuntimeUI.Label(card.transform, "Level", 22, RuntimeUI.Muted, TextAnchor.MiddleCenter,
                new Vector2(0f, 190f), new Vector2(400f, 32f));

            RuntimeUI.Button(card.transform, "RESUME", new Vector2(0f, 110f), new Vector2(420f, 76f), ResumeGame, null, 34);
            RuntimeUI.Button(card.transform, "RESTART LEVEL", new Vector2(0f, 22f), new Vector2(420f, 76f), RestartLevel, null, 30);
            RuntimeUI.Button(card.transform, "OPTIONS", new Vector2(0f, -66f), new Vector2(420f, 76f), OpenOptions, null, 32);
            RuntimeUI.Button(card.transform, "MAIN MENU", new Vector2(0f, -154f), new Vector2(420f, 76f), GoToMenu, RuntimeUI.Panel, 30);
            RuntimeUI.Label(card.transform, "Esc / P to resume", 20, RuntimeUI.Muted, TextAnchor.MiddleCenter,
                new Vector2(0f, -250f), new Vector2(420f, 30f));

            pauseRoot.SetActive(false);
        }

        static void PlaceTopLeft(RectTransform rt, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        void RefreshStatic()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            levelText.text = "LEVEL " + gm.CurrentLevel.ToString("00");
            levelNameText.text = gm.CurrentLevelName;
            UpdateHud();
        }

        void Update()
        {
            if (GameManager.Instance == null) return;
            UpdateHud();

            if (damageAlpha > 0f)
            {
                damageAlpha = Mathf.Max(0f, damageAlpha - Time.unscaledDeltaTime * 1.8f);
                var c = damageImage.color;
                c.a = damageAlpha;
                damageImage.color = c;
            }
        }

        void UpdateHud()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            if (player == null) player = gm.Player != null ? gm.Player : FindFirstObjectByType<PlayerController>();

            timerText.text = GameManager.FormatTime(gm.Timer);
            coinText.text = gm.Coins + " / " + gm.TotalCoins;
            scoreText.text = "SCORE " + gm.Score;

            for (int i = 0; i < lifePips.Count; i++)
            {
                bool filled = i < gm.Lives;
                lifePips[i].color = filled ? new Color(1f, 0.33f, 0.38f) : new Color(0.26f, 0.32f, 0.42f, 0.55f);
                lifePips[i].transform.localScale = filled ? Vector3.one : Vector3.one * 0.82f;
            }

            if (player != null)
            {
                float stamina = player.StaminaNormalized;
                if (Mathf.Abs(stamina - lastStamina) > 0.002f)
                {
                    lastStamina = stamina;
                    staminaFill.fillAmount = stamina;
                    staminaFill.color = stamina < 0.25f
                        ? new Color(1f, 0.4f, 0.3f)
                        : new Color(0.3f, 0.95f, 0.75f);
                }
                staminaText.text = player.IsSprinting ? "STAMINA — SPRINTING" : "STAMINA";
            }
        }

        // ---------------------------------------------------------- public API

        public void TogglePause()
        {
            var gm = GameManager.Instance;
            if (gm == null || !gm.IsPlaying) return;
            if (gm.IsPaused) ResumeGame(); else PauseGame();
        }

        public void PauseGame()
        {
            var gm = GameManager.Instance;
            if (gm == null || !gm.IsPlaying) return;
            gm.SetPaused(true);
            pauseRoot.SetActive(true);
            pauseRoot.transform.SetAsLastSibling();
            if (optionsRoot != null) { Destroy(optionsRoot); optionsRoot = null; }
        }

        public void ResumeGame()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            if (optionsRoot != null) { Destroy(optionsRoot); optionsRoot = null; }
            gm.SetPaused(false);
            pauseRoot.SetActive(false);
        }

        void RestartLevel()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            gm.SetPaused(false);
            gm.RestartLevel();
        }

        void GoToMenu()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            gm.SetPaused(false);
            gm.ReturnToMainMenu();
        }

        void OpenOptions()
        {
            if (optionsRoot != null) { Destroy(optionsRoot); optionsRoot = null; }
            optionsRoot = OptionsUI.Build(canvas.transform, null);
        }

        public void CoinPop()
        {
            if (coinRoutine != null) StopCoroutine(coinRoutine);
            coinRoutine = StartCoroutine(CoinPopRoutine());
        }

        IEnumerator CoinPopRoutine()
        {
            if (coinIcon == null) yield break;
            float t = 0f;
            while (t < 0.25f)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Sin(Mathf.Clamp01(t / 0.25f) * Mathf.PI);
                coinIcon.localScale = Vector3.one * (1f + k * 0.35f);
                yield return null;
            }
            coinIcon.localScale = Vector3.one;
        }

        public void ShowToast(string message, float duration = 1.6f)
        {
            if (toastText == null) return;
            toastText.text = message;
            if (toastRoutine != null) StopCoroutine(toastRoutine);
            toastRoutine = StartCoroutine(ToastRoutine(duration));
        }

        IEnumerator ToastRoutine(float duration)
        {
            toastGroup.alpha = 1f;
            yield return new WaitForSecondsRealtime(duration);
            float t = 0f;
            while (t < 0.35f)
            {
                t += Time.unscaledDeltaTime;
                toastGroup.alpha = 1f - Mathf.Clamp01(t / 0.35f);
                yield return null;
            }
            toastGroup.alpha = 0f;
        }

        public void FlashDamage()
        {
            damageAlpha = 0.38f;
            var c = damageImage.color;
            c.a = damageAlpha;
            damageImage.color = c;
        }

        public void FadeToBlack(float duration)
        {
            if (fadeRoutine != null) StopCoroutine(fadeRoutine);
            fadeRoutine = StartCoroutine(FadeRoutine(0f, 1f, duration));
        }

        public void FadeFromBlack(float duration)
        {
            if (fadeRoutine != null) StopCoroutine(fadeRoutine);
            fadeRoutine = StartCoroutine(FadeRoutine(1f, 0f, duration));
        }

        IEnumerator FadeRoutine(float from, float to, float duration)
        {
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                var c = fadeImage.color;
                c.a = Mathf.Lerp(from, to, Mathf.Clamp01(t / duration));
                fadeImage.color = c;
                yield return null;
            }
            var final = fadeImage.color;
            final.a = to;
            fadeImage.color = final;
        }
    }
}
