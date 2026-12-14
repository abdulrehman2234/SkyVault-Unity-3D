using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace StylizedPlatformer
{
    /// <summary>
    /// Small runtime uGUI factory so menus/HUD can be built consistently from code
    /// without fragile scene references. Uses the Kenney sprites in Resources/UI.
    /// </summary>
    public static class RuntimeUI
    {
        public static readonly Color Ink = new Color(0.05f, 0.08f, 0.14f, 0.94f);
        public static readonly Color Panel = new Color(0.08f, 0.16f, 0.29f, 0.96f);
        public static readonly Color PanelLight = new Color(0.12f, 0.24f, 0.42f, 0.96f);
        public static readonly Color Accent = new Color(1f, 0.78f, 0.20f, 1f);
        public static readonly Color AccentSoft = new Color(0.35f, 0.9f, 1f, 1f);
        public static readonly Color TextColor = new Color(0.96f, 0.98f, 1f, 1f);
        public static readonly Color Muted = new Color(0.68f, 0.76f, 0.86f, 1f);

        static Font font;
        public static Font UIFont
        {
            get
            {
                if (font == null)
                {
                    font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                    if (font == null) font = Font.CreateDynamicFontFromOSFont("Segoe UI", 32);
                }
                return font;
            }
        }

        public static Sprite LoadSprite(string name)
        {
            var s = Resources.Load<Sprite>("UI/" + name);
            if (s != null) return s;
            // common aliases
            if (name == "panel") return Resources.Load<Sprite>("UI/button_rectangle_depth_gradient");
            return null;
        }

        static Sprite heart;
        /// <summary>Procedural heart icon (crisp at HUD sizes) so lives read at a glance.</summary>
        public static Sprite HeartSprite()
        {
            if (heart != null) return heart;

            const int size = 96;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "Runtime Heart",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[size * size];
            for (int py = 0; py < size; py++)
            {
                for (int px = 0; px < size; px++)
                {
                    int inside = 0;
                    for (int sy = 0; sy < 2; sy++)
                    {
                        for (int sx = 0; sx < 2; sx++)
                        {
                            float u = (px + 0.25f + sx * 0.5f) / size;
                            float v = (py + 0.25f + sy * 0.5f) / size;
                            float x = (u - 0.5f) * 2.55f;
                            float y = (v - 0.47f) * 2.55f;
                            float a = x * x + y * y - 1f;
                            if (a * a * a - x * x * y * y * y <= 0f) inside++;
                        }
                    }
                    byte alpha = (byte)(inside * 255 / 4);
                    pixels[py * size + px] = new Color32(255, 255, 255, alpha);
                }
            }
            tex.SetPixels32(pixels);
            tex.Apply(false, true);
            heart = Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
            heart.name = "Heart";
            return heart;
        }

        static Sprite panelSprite;
        /// <summary>
        /// Procedural rounded panel with a proper 9-slice border and a soft rim.
        /// The Kenney button textures have no slice borders, so stretching them to
        /// card sizes smears their depth band; this keeps large panels clean.
        /// </summary>
        public static Sprite PanelSprite()
        {
            if (panelSprite != null) return panelSprite;

            const int size = 72;
            const float radius = 16f;
            const float rimWidth = 3f;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "Runtime Panel",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[size * size];
            for (int py = 0; py < size; py++)
            {
                for (int px = 0; px < size; px++)
                {
                    float x = px + 0.5f;
                    float y = py + 0.5f;
                    float ix = Mathf.Clamp(x, radius, size - radius);
                    float iy = Mathf.Clamp(y, radius, size - radius);
                    float dx = x - ix, dy = y - iy;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy) - radius;
                    float alpha = Mathf.Clamp01(0.5f - dist);

                    float edge = Mathf.Min(Mathf.Min(x, size - x), Mathf.Min(y, size - y));
                    float rim = Mathf.Clamp01(edge / rimWidth);
                    float depth = Mathf.Lerp(0.78f, 1f, Mathf.Clamp01(y / 10f));
                    float grad = Mathf.Lerp(0.88f, 1.02f, y / size);
                    float lum = Mathf.Clamp01(grad * Mathf.Lerp(0.58f, 1f, rim) * depth);

                    byte v = (byte)(lum * 255f);
                    pixels[py * size + px] = new Color32(v, v, v, (byte)(alpha * 255f));
                }
            }
            tex.SetPixels32(pixels);
            tex.Apply(false, true);
            panelSprite = Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f,
                0, SpriteMeshType.FullRect, new Vector4(24f, 24f, 24f, 24f));
            panelSprite.name = "Runtime Panel";
            return panelSprite;
        }

        public static void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            var go = new GameObject("Event System", typeof(EventSystem), typeof(InputSystemUIInputModule));
            var module = go.GetComponent<InputSystemUIInputModule>();
            if (module != null)
            {
                var method = module.GetType().GetMethod("AssignDefaultActions");
                if (method != null) method.Invoke(module, null);
            }
        }

        public static Canvas CreateCanvas(string name, int sortOrder = 0)
        {
            EnsureEventSystem();
            var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortOrder;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        public static RectTransform Rect(GameObject go)
        {
            var rt = go.GetComponent<RectTransform>();
            if (rt == null) rt = go.AddComponent<RectTransform>();
            return rt;
        }

        public static RectTransform Place(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
            Vector2 anchoredPos, Vector2 size)
        {
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            return rt;
        }

        public static RectTransform Stretch(RectTransform rt, float left = 0f, float bottom = 0f, float right = 0f, float top = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
            return rt;
        }

        public static Image Image(Transform parent, string name, Sprite sprite, Color color,
            Vector2 pos = default, Vector2 size = default, bool raycast = false)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = raycast;
            img.type = sprite != null ? UnityEngine.UI.Image.Type.Sliced : UnityEngine.UI.Image.Type.Simple;
            var rt = Place(Rect(go), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, size);
            if (size == default) Stretch(rt);
            return img;
        }

        public static Image FullscreenImage(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            Stretch(Rect(go));
            return img;
        }

        public static Text Label(Transform parent, string text, int size, Color color,
            TextAnchor alignment = TextAnchor.MiddleCenter, Vector2 pos = default, Vector2 box = default,
            bool bold = false, string name = "Label")
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<Text>();
            t.font = UIFont;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = alignment;
            t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            var sh = go.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.55f);
            sh.effectDistance = new Vector2(2f, -2f);
            var rt = Place(Rect(go), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, box);
            if (box == default) Stretch(rt);
            return t;
        }

        public static Button Button(Transform parent, string label, Vector2 pos, Vector2 size, Action onClick,
            Color? tint = null, int fontSize = 42)
        {
            var go = new GameObject("Button " + label, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = LoadSprite("button_rectangle_depth_gradient");
            img.color = tint ?? PanelLight;
            img.type = UnityEngine.UI.Image.Type.Sliced;
            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
            colors.pressedColor = new Color(0.82f, 0.88f, 1f, 1f);
            colors.selectedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
            colors.disabledColor = new Color(0.4f, 0.45f, 0.5f, 0.7f);
            btn.colors = colors;
            Place(Rect(go), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, size).sizeDelta = size;

            var text = Label(go.transform, label, fontSize, TextColor, TextAnchor.MiddleCenter, Vector2.zero, Vector2.zero, true, "Text");
            Stretch(text.rectTransform, 10f, 4f, 10f, 4f);

            btn.onClick.AddListener(() =>
            {
                AudioManager.EnsureInstance().PlayUi();
                onClick?.Invoke();
            });
            return btn;
        }

        public static Slider Slider(Transform parent, Vector2 pos, Vector2 size, float value, Action<float> onChange)
        {
            var go = new GameObject("Slider", typeof(RectTransform), typeof(Slider));
            go.transform.SetParent(parent, false);
            Place(Rect(go), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, size);
            var slider = go.GetComponent<Slider>();

            var bg = Image(go.transform, "Background", LoadSprite("button_rectangle_depth_flat"),
                new Color(0.04f, 0.08f, 0.13f, 1f), Vector2.zero, Vector2.zero);
            Stretch(bg.rectTransform, 0f, size.y * 0.35f, 0f, size.y * 0.35f);

            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            var fillAreaRt = Stretch(Rect(fillArea), 4f, size.y * 0.35f + 3f, 4f, size.y * 0.35f + 3f);

            var fill = Image(fillArea.transform, "Fill", LoadSprite("button_rectangle_flat"), Accent, Vector2.zero, Vector2.zero);
            Stretch(fill.rectTransform);

            var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(go.transform, false);
            Stretch(Rect(handleArea), 8f, 0f, 8f, 0f);

            var handle = Image(handleArea.transform, "Handle", LoadSprite("check_round_color"), Color.white, Vector2.zero, new Vector2(size.y, size.y));
            var handleRt = handle.rectTransform;
            handleRt.anchorMin = new Vector2(0f, 0f);
            handleRt.anchorMax = new Vector2(0f, 1f);
            handleRt.sizeDelta = new Vector2(size.y, 0f);

            slider.fillRect = fill.rectTransform;
            slider.handleRect = handleRt;
            slider.targetGraphic = handle;
            slider.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = value;
            slider.onValueChanged.AddListener(v => onChange?.Invoke(v));
            return slider;
        }

        public static Toggle Toggle(Transform parent, Vector2 pos, bool value, Action<bool> onChange, string label = "")
        {
            var go = new GameObject("Toggle", typeof(RectTransform), typeof(Toggle));
            go.transform.SetParent(parent, false);
            Place(Rect(go), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, new Vector2(56f, 56f));

            var onColor = new Color(0.2f, 0.68f, 0.42f, 1f);
            var offColor = new Color(0.1f, 0.16f, 0.25f, 1f);
            var bg = Image(go.transform, "Background", LoadSprite("button_round_depth_flat"),
                value ? onColor : offColor, Vector2.zero, new Vector2(56f, 56f));
            var check = Image(go.transform, "Checkmark", LoadSprite("checkmark"), Color.white, Vector2.zero, new Vector2(34f, 34f));
            var toggle = go.GetComponent<Toggle>();
            toggle.targetGraphic = bg;
            toggle.graphic = check;
            toggle.colors = new ColorBlock
            {
                normalColor = Color.white,
                highlightedColor = new Color(0.88f, 0.94f, 1f),
                pressedColor = new Color(0.8f, 0.86f, 0.95f),
                selectedColor = Color.white,
                disabledColor = new Color(0.55f, 0.55f, 0.55f),
                colorMultiplier = 1f,
                fadeDuration = 0.08f
            };
            toggle.isOn = value;
            toggle.onValueChanged.AddListener(v =>
            {
                bg.color = v ? onColor : offColor;
                onChange?.Invoke(v);
            });
            return toggle;
        }

        public static Text ToastLabel(Transform parent, int size, Color color)
        {
            return Label(parent, "", size, color, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(900f, 80f), true, "Toast");
        }
    }
}
