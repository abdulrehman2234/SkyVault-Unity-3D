using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace StylizedPlatformer
{
    /// <summary>Shared options screen, built at runtime and usable from menu or pause.</summary>
    public static class OptionsUI
    {
        public static GameObject Build(Transform parent, Action onClose)
        {
            var settings = SettingsManager.EnsureInstance();

            var overlay = new GameObject("Options Overlay", typeof(RectTransform));
            overlay.transform.SetParent(parent, false);
            RuntimeUI.Stretch(RuntimeUI.Rect(overlay));

            RuntimeUI.FullscreenImage(overlay.transform, "Dim", new Color(0.01f, 0.03f, 0.07f, 0.88f)).raycastTarget = true;

            var card = RuntimeUI.Image(overlay.transform, "Card", RuntimeUI.PanelSprite(),
                RuntimeUI.Panel, Vector2.zero, new Vector2(1280f, 800f), true);
            var cardRt = card.rectTransform;

            RuntimeUI.Label(card.transform, "OPTIONS", 64, RuntimeUI.Accent, TextAnchor.MiddleCenter,
                new Vector2(0f, 330f), new Vector2(600f, 90f), true);

            float colX = 400f;
            BuildAudioColumn(card.transform, settings, -colX, 40f);
            BuildControlsColumn(card.transform, settings, 0f, 40f);
            BuildGraphicsColumn(card.transform, settings, colX, 40f);

            RuntimeUI.Button(card.transform, "BACK", new Vector2(0f, -315f), new Vector2(300f, 78f),
                () => { UnityEngine.Object.Destroy(overlay); onClose?.Invoke(); }, RuntimeUI.Accent, 38);

            return overlay;
        }

        static Text SectionHeader(Transform parent, string text, float x, float y)
        {
            return RuntimeUI.Label(parent, text, 32, RuntimeUI.AccentSoft, TextAnchor.MiddleCenter,
                new Vector2(x, y), new Vector2(380f, 46f), true);
        }

        static void BuildAudioColumn(Transform parent, SettingsManager settings, float x, float y)
        {
            SectionHeader(parent, "AUDIO", x, y + 160f);

            SliderRow(parent, "Master", x, y + 70f, settings.MasterVolume, v => settings.SetMaster(v));
            SliderRow(parent, "Music", x, y - 20f, settings.MusicVolume, v => settings.SetMusic(v));
            SliderRow(parent, "SFX", x, y - 110f, settings.SfxVolume, v => settings.SetSfx(v));
        }

        static void BuildControlsColumn(Transform parent, SettingsManager settings, float x, float y)
        {
            SectionHeader(parent, "CONTROLS", x, y + 160f);

            RuntimeUI.Label(parent, "Camera Sensitivity", 26, RuntimeUI.TextColor, TextAnchor.MiddleLeft,
                new Vector2(x - 150f, y + 80f), new Vector2(260f, 40f));
            var val = RuntimeUI.Label(parent, settings.CameraSensitivity.ToString("0.00"), 26, RuntimeUI.Accent,
                TextAnchor.MiddleRight, new Vector2(x + 165f, y + 80f), new Vector2(80f, 40f), true);
            var slider = RuntimeUI.Slider(parent, new Vector2(x, y + 25f), new Vector2(360f, 34f),
                Mathf.InverseLerp(0.25f, 3f, settings.CameraSensitivity), v =>
                {
                    float mapped = Mathf.Lerp(0.25f, 3f, v);
                    val.text = mapped.ToString("0.00");
                    settings.SetSensitivity(mapped);
                });
            slider.minValue = 0f;
            slider.maxValue = 1f;

            RuntimeUI.Label(parent, "Invert Y-Axis", 26, RuntimeUI.TextColor, TextAnchor.MiddleLeft,
                new Vector2(x - 120f, y - 110f), new Vector2(280f, 40f));
            ToggleRow(parent, x, y - 110f, settings.InvertY, settings.SetInvertY);

            RuntimeUI.Label(parent, "Mouse look is active while playing.\nEsc / P pauses.", 20, RuntimeUI.Muted,
                TextAnchor.MiddleCenter, new Vector2(x, y - 220f), new Vector2(360f, 70f));
        }

        static void ToggleRow(Transform parent, float x, float y, bool value, Action<bool> onChange)
        {
            var state = RuntimeUI.Label(parent, value ? "ON" : "OFF", 20,
                value ? RuntimeUI.AccentSoft : RuntimeUI.Muted, TextAnchor.MiddleRight,
                new Vector2(x + 78f, y), new Vector2(70f, 40f), true);
            RuntimeUI.Toggle(parent, new Vector2(x + 150f, y), value, v =>
            {
                state.text = v ? "ON" : "OFF";
                state.color = v ? RuntimeUI.AccentSoft : RuntimeUI.Muted;
                onChange?.Invoke(v);
            });
        }

        static void BuildGraphicsColumn(Transform parent, SettingsManager settings, float x, float y)
        {
            SectionHeader(parent, "GRAPHICS", x, y + 160f);

            RuntimeUI.Label(parent, "Quality Preset", 26, RuntimeUI.TextColor, TextAnchor.MiddleLeft,
                new Vector2(x - 60f, y + 80f), new Vector2(240f, 40f));

            var buttons = new List<Button>();
            string[] names = { "LOW", "MED", "HIGH" };
            for (int i = 0; i < 3; i++)
            {
                int index = i;
                var b = RuntimeUI.Button(parent, names[i], new Vector2(x - 105f + i * 108f, y + 25f),
                    new Vector2(100f, 52f), () =>
                    {
                        settings.SetQuality(index);
                        RefreshQuality(buttons, index);
                    }, settings.QualityPreset == i ? RuntimeUI.Accent : RuntimeUI.PanelLight, 22);
                buttons.Add(b);
            }
            RefreshQuality(buttons, settings.QualityPreset);

#if UNITY_WEBGL && !UNITY_EDITOR
            // Resolution, fullscreen and vsync are controlled by the browser / player frame on the web.
            RuntimeUI.Label(parent, "Display size and fullscreen follow\nyour browser window.\nUse the fullscreen button below the game.",
                20, RuntimeUI.Muted, TextAnchor.MiddleCenter, new Vector2(x, y - 110f), new Vector2(380f, 110f));
#else
            RuntimeUI.Label(parent, "Resolution", 26, RuntimeUI.TextColor, TextAnchor.MiddleLeft,
                new Vector2(x - 130f, y - 80f), new Vector2(200f, 40f));
            var resLabel = RuntimeUI.Label(parent, SettingsManager.ResolutionLabel(settings.ResolutionIndex), 22, RuntimeUI.TextColor,
                TextAnchor.MiddleCenter, new Vector2(x + 30f, y - 80f), new Vector2(160f, 40f), true);
            RuntimeUI.Button(parent, "<", new Vector2(x + 120f, y - 80f), new Vector2(46f, 46f), () =>
            {
                settings.SetResolution(SettingsManager.StepResolution(settings.ResolutionIndex, -1));
                resLabel.text = SettingsManager.ResolutionLabel(settings.ResolutionIndex);
            }, RuntimeUI.PanelLight, 28);
            RuntimeUI.Button(parent, ">", new Vector2(x + 172f, y - 80f), new Vector2(46f, 46f), () =>
            {
                settings.SetResolution(SettingsManager.StepResolution(settings.ResolutionIndex, 1));
                resLabel.text = SettingsManager.ResolutionLabel(settings.ResolutionIndex);
            }, RuntimeUI.PanelLight, 28);

            RuntimeUI.Label(parent, "Fullscreen", 26, RuntimeUI.TextColor, TextAnchor.MiddleLeft,
                new Vector2(x - 115f, y - 160f), new Vector2(240f, 40f));
            ToggleRow(parent, x, y - 160f, settings.Fullscreen, settings.SetFullscreen);

            RuntimeUI.Label(parent, "VSync", 26, RuntimeUI.TextColor, TextAnchor.MiddleLeft,
                new Vector2(x - 115f, y - 230f), new Vector2(240f, 40f));
            ToggleRow(parent, x, y - 230f, settings.VSync, settings.SetVSync);
#endif
        }

        static void SliderRow(Transform parent, string label, float x, float y, float value, Action<float> onChange)
        {
            RuntimeUI.Label(parent, label, 26, RuntimeUI.TextColor, TextAnchor.MiddleLeft,
                new Vector2(x - 150f, y + 48f), new Vector2(160f, 40f));
            var pct = RuntimeUI.Label(parent, Mathf.RoundToInt(value * 100f) + "%", 24, RuntimeUI.Accent,
                TextAnchor.MiddleRight, new Vector2(x + 160f, y + 48f), new Vector2(80f, 40f), true);
            RuntimeUI.Slider(parent, new Vector2(x, y), new Vector2(360f, 34f), value, v =>
            {
                pct.text = Mathf.RoundToInt(v * 100f) + "%";
                onChange(v);
            });
        }

        static void RefreshQuality(List<Button> buttons, int selected)
        {
            for (int i = 0; i < buttons.Count; i++)
            {
                if (buttons[i] == null) continue;
                buttons[i].image.color = i == selected ? RuntimeUI.Accent : RuntimeUI.PanelLight;
            }
        }

    }
}
