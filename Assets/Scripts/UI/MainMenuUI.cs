using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace StylizedPlatformer
{
    /// <summary>Builds the main menu, level select grid, controls guide and options.</summary>
    public class MainMenuUI : MonoBehaviour
    {
        Canvas canvas;
        GameObject levelSelectRoot;
        GameObject controlsRoot;
        GameObject optionsRoot;

        void Awake()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            SettingsManager.EnsureInstance();
            AudioManager.EnsureInstance().PlayMusic();

            Build();
        }

        void Build()
        {
            canvas = RuntimeUI.CreateCanvas("Main Menu Canvas", 5);
            var root = canvas.transform;

            // soft vignette so text pops against the 3D backdrop
            var vignette = RuntimeUI.FullscreenImage(root, "Vignette", new Color(0.02f, 0.04f, 0.09f, 0.38f));
            vignette.raycastTarget = false;

            var menuPanel = RuntimeUI.Image(root, "Menu Panel", RuntimeUI.PanelSprite(),
                new Color(0.04f, 0.09f, 0.17f, 0.86f), Vector2.zero, new Vector2(600f, 830f), true);
            menuPanel.rectTransform.anchorMin = menuPanel.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            menuPanel.rectTransform.pivot = new Vector2(0f, 0.5f);
            menuPanel.rectTransform.anchoredPosition = new Vector2(70f, 0f);

            // title block (anchored to the left column)
            var title = RuntimeUI.Label(root, "SKYVAULT", 104, RuntimeUI.TextColor, TextAnchor.MiddleLeft,
                Vector2.zero, new Vector2(900f, 140f), true, "Title");
            PlaceLeft(title.rectTransform, new Vector2(112f, 330f), new Vector2(1000f, 140f));

            var subtitle = RuntimeUI.Label(root, "ADVENTURE", 58, RuntimeUI.Accent, TextAnchor.MiddleLeft,
                Vector2.zero, new Vector2(900f, 80f), true, "Subtitle");
            PlaceLeft(subtitle.rectTransform, new Vector2(116f, 240f), new Vector2(900f, 80f));

            var tagline = RuntimeUI.Label(root, "A 3D STYLIZED PLATFORMER  •  10 LEVELS", 20, RuntimeUI.Muted,
                TextAnchor.MiddleLeft, Vector2.zero, new Vector2(900f, 40f), true, "Tagline");
            PlaceLeft(tagline.rectTransform, new Vector2(120f, 190f), new Vector2(900f, 40f));

            float y = 80f;
            // menu buttons anchored to the left column
            var play = RuntimeUI.Button(root, "PLAY", Vector2.zero, new Vector2(360f, 74f), () =>
                GameManager.EnsureInstance().StartNewGame(), RuntimeUI.Accent, 38);
            PlaceLeft(play.GetComponent<RectTransform>(), new Vector2(120f, y), new Vector2(360f, 74f));

            var cont = RuntimeUI.Button(root, "CONTINUE", Vector2.zero, new Vector2(360f, 70f), () =>
                GameManager.EnsureInstance().ContinueGame(), RuntimeUI.PanelLight, 30);
            PlaceLeft(cont.GetComponent<RectTransform>(), new Vector2(120f, y - 88f), new Vector2(360f, 70f));

            var levelSelect = RuntimeUI.Button(root, "LEVEL SELECT", Vector2.zero, new Vector2(360f, 70f),
                OpenLevelSelect, RuntimeUI.PanelLight, 28);
            PlaceLeft(levelSelect.GetComponent<RectTransform>(), new Vector2(120f, y - 176f), new Vector2(360f, 70f));

            var options = RuntimeUI.Button(root, "OPTIONS", Vector2.zero, new Vector2(360f, 70f),
                OpenOptions, RuntimeUI.PanelLight, 30);
            PlaceLeft(options.GetComponent<RectTransform>(), new Vector2(120f, y - 264f), new Vector2(360f, 70f));

            var controls = RuntimeUI.Button(root, "CONTROLS", Vector2.zero, new Vector2(360f, 70f),
                OpenControls, RuntimeUI.PanelLight, 30);
            PlaceLeft(controls.GetComponent<RectTransform>(), new Vector2(120f, y - 352f), new Vector2(360f, 70f));

            var quit = RuntimeUI.Button(root, "QUIT", Vector2.zero, new Vector2(360f, 70f), QuitGame,
                new Color(0.32f, 0.16f, 0.2f, 0.95f), 30);
            PlaceLeft(quit.GetComponent<RectTransform>(), new Vector2(120f, y - 440f), new Vector2(360f, 70f));

            var footer = RuntimeUI.Label(root, "WASD MOVE   •   SHIFT SPRINT   •   CTRL SLIDE   •   SPACE JUMP",
                19, new Color(0.75f, 0.83f, 0.92f, 0.9f), TextAnchor.MiddleLeft, Vector2.zero, new Vector2(1100f, 34f), true, "Footer");
            footer.rectTransform.anchorMin = footer.rectTransform.anchorMax = new Vector2(0f, 0f);
            footer.rectTransform.pivot = new Vector2(0f, 0f);
            footer.rectTransform.anchoredPosition = new Vector2(112f, 56f);

            var version = RuntimeUI.Label(root, "v1.0  •  Unity URP", 16, new Color(0.6f, 0.7f, 0.8f, 0.7f),
                TextAnchor.MiddleRight, Vector2.zero, new Vector2(400f, 30f));
            version.rectTransform.anchorMin = version.rectTransform.anchorMax = new Vector2(1f, 0f);
            version.rectTransform.pivot = new Vector2(1f, 0f);
            version.rectTransform.anchoredPosition = new Vector2(-40f, 54f);
        }

        static void PlaceLeft(RectTransform rt, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 0.5f);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        // ---------------------------------------------------------- level select

        void OpenLevelSelect()
        {
            if (levelSelectRoot != null) { Destroy(levelSelectRoot); return; }
            AudioManager.EnsureInstance().PlayUi();
            levelSelectRoot = RuntimeUI.FullscreenImage(canvas.transform, "Level Select", new Color(0.01f, 0.03f, 0.07f, 0.9f)).gameObject;
            var dim = levelSelectRoot.GetComponent<Image>();
            dim.raycastTarget = true;
            levelSelectRoot.transform.SetAsLastSibling();

            var card = RuntimeUI.Image(levelSelectRoot.transform, "Card", RuntimeUI.PanelSprite(),
                RuntimeUI.Panel, Vector2.zero, new Vector2(1500f, 820f), true);

            RuntimeUI.Label(card.transform, "LEVEL SELECT", 64, RuntimeUI.Accent, TextAnchor.MiddleCenter,
                new Vector2(0f, 340f), new Vector2(800f, 90f), true);

            int unlocked = GameManager.UnlockedLevel;
            RuntimeUI.Label(card.transform, "Unlocked " + unlocked + " of 10  •  finish a level to unlock the next",
                22, RuntimeUI.Muted, TextAnchor.MiddleCenter, new Vector2(0f, 282f), new Vector2(900f, 36f));

            for (int i = 0; i < 10; i++)
            {
                int level = i + 1;
                int col = i % 5;
                int row = i / 5;
                BuildLevelCard(card.transform, level,
                    new Vector2(-560f + col * 280f, 120f - row * 230f));
            }

            RuntimeUI.Button(card.transform, "BACK", new Vector2(0f, -340f), new Vector2(300f, 68f), () =>
            {
                Destroy(levelSelectRoot);
                levelSelectRoot = null;
            }, RuntimeUI.Accent, 30);
        }

        void BuildLevelCard(Transform parent, int level, Vector2 pos)
        {
            bool unlocked = GameManager.IsUnlocked(level);
            bool completed = GameManager.HasCompleted(level);
            int stars = GameManager.StarsFor(level);

            var go = new GameObject("Level " + level, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = RuntimeUI.PanelSprite();
            img.type = Image.Type.Sliced;
            img.color = unlocked ? RuntimeUI.PanelLight : new Color(0.09f, 0.12f, 0.17f, 0.92f);
            RuntimeUI.Place(go.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), pos, new Vector2(260f, 210f));

            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            btn.interactable = unlocked;
            btn.onClick.AddListener(() =>
            {
                AudioManager.EnsureInstance().PlayUi();
                GameManager.EnsureInstance().LoadLevel(level);
            });

            RuntimeUI.Label(go.transform, level.ToString("00"), 46, unlocked ? RuntimeUI.Accent : new Color(0.4f, 0.45f, 0.5f),
                TextAnchor.UpperLeft, new Vector2(0f, 0f), new Vector2(80f, 50f), true, "Number")
                .rectTransform.anchoredPosition = new Vector2(-92f, 72f);

            RuntimeUI.Label(go.transform, GameManager.LevelTitles[level - 1], 18,
                unlocked ? RuntimeUI.TextColor : new Color(0.5f, 0.55f, 0.62f), TextAnchor.UpperLeft,
                Vector2.zero, new Vector2(210f, 48f), true, "Name").rectTransform.anchoredPosition = new Vector2(-22f, 34f);

            if (!unlocked)
            {
                var lockIcon = RuntimeUI.Image(go.transform, "Lock", RuntimeUI.LoadSprite("locked"),
                    new Color(0.55f, 0.6f, 0.68f), Vector2.zero, new Vector2(54f, 54f));
                lockIcon.rectTransform.anchoredPosition = new Vector2(0f, -18f);
                RuntimeUI.Label(go.transform, "LOCKED", 18, new Color(0.55f, 0.6f, 0.68f),
                    TextAnchor.MiddleCenter, new Vector2(0f, -72f), new Vector2(200f, 28f), true, "Locked");
            }
            else
            {
                string time = completed ? GameManager.FormatTime(GameManager.BestTime(level)) : "NOT CLEARED";
                RuntimeUI.Label(go.transform, time, 20, completed ? RuntimeUI.AccentSoft : RuntimeUI.Muted,
                    TextAnchor.MiddleCenter, new Vector2(0f, -38f), new Vector2(220f, 30f), true, "Best");

                for (int s = 0; s < 3; s++)
                {
                    var star = RuntimeUI.Image(go.transform, "Star " + s, RuntimeUI.LoadSprite("star"),
                        s < stars ? new Color(1f, 0.82f, 0.2f) : new Color(0.3f, 0.35f, 0.42f),
                        Vector2.zero, new Vector2(30f, 30f));
                    star.rectTransform.anchoredPosition = new Vector2(-40f + s * 40f, -78f);
                }
            }
        }

        // ---------------------------------------------------------- controls

        void OpenControls()
        {
            if (controlsRoot != null) { Destroy(controlsRoot); return; }
            AudioManager.EnsureInstance().PlayUi();
            controlsRoot = RuntimeUI.FullscreenImage(canvas.transform, "Controls", new Color(0.01f, 0.03f, 0.07f, 0.9f)).gameObject;
            controlsRoot.GetComponent<Image>().raycastTarget = true;
            controlsRoot.transform.SetAsLastSibling();

            var card = RuntimeUI.Image(controlsRoot.transform, "Card", RuntimeUI.PanelSprite(),
                RuntimeUI.Panel, Vector2.zero, new Vector2(960f, 730f), true);

            RuntimeUI.Label(card.transform, "CONTROLS", 62, RuntimeUI.Accent, TextAnchor.MiddleCenter,
                new Vector2(0f, 295f), new Vector2(700f, 86f), true);

            (string key, string desc)[] rows =
            {
                ("W A S D", "Move (camera relative)"),
                ("MOUSE", "Look / orbit camera"),
                ("LEFT SHIFT", "Sprint (uses stamina)"),
                ("LEFT CTRL", "Crouch / slide under hurdles"),
                ("SPACE", "Jump — press again for double jump"),
                ("ESC / P", "Pause / resume"),
            };

            for (int i = 0; i < rows.Length; i++)
            {
                float y = 200f - i * 80f;
                var keyBg = RuntimeUI.Image(card.transform, "Key " + i, RuntimeUI.LoadSprite("button_rectangle_depth_flat"),
                    new Color(0.15f, 0.32f, 0.52f, 1f), new Vector2(-250f, y), new Vector2(250f, 52f));
                RuntimeUI.Label(keyBg.transform, rows[i].key, 22, RuntimeUI.TextColor, TextAnchor.MiddleCenter,
                    Vector2.zero, new Vector2(240f, 48f), true);
                RuntimeUI.Label(card.transform, rows[i].desc, 24, RuntimeUI.TextColor, TextAnchor.MiddleLeft,
                    new Vector2(120f, y), new Vector2(500f, 50f));
            }

            RuntimeUI.Button(card.transform, "BACK", new Vector2(0f, -300f), new Vector2(300f, 66f), () =>
            {
                Destroy(controlsRoot);
                controlsRoot = null;
            }, RuntimeUI.Accent, 30);
        }

        // ---------------------------------------------------------- options / quit

        void OpenOptions()
        {
            if (optionsRoot != null) { Destroy(optionsRoot); return; }
            optionsRoot = OptionsUI.Build(canvas.transform, () => optionsRoot = null);
        }

        void QuitGame()
        {
            AudioManager.EnsureInstance().PlayUi();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
