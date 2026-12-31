using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MalaysiaFootballManager.UI
{
    public static class UiFactory
    {
        public static Font DefaultFont =>
            Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");

        public static RectTransform CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            Stretch(rt, anchorMin, anchorMax);
            go.GetComponent<Image>().color = color;
            return rt;
        }

        public static Text CreateLabel(Transform parent, string name, string text, int size, FontStyle style,
            Vector2 anchorMin, Vector2 anchorMax, TextAnchor align, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            Stretch(go.GetComponent<RectTransform>(), anchorMin, anchorMax);
            var label = go.GetComponent<Text>();
            label.font = DefaultFont;
            label.text = text;
            label.fontSize = size;
            label.fontStyle = style;
            label.alignment = align;
            label.color = color;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            return label;
        }

        public static Button CreateButton(Transform parent, string name, string caption, Vector2 anchorMin, Vector2 anchorMax, UnityAction onClick, int fontSize = 26)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            Stretch(go.GetComponent<RectTransform>(), anchorMin, anchorMax);
            go.GetComponent<Image>().color = new Color(0.12f, 0.28f, 0.18f, 0.96f);
            var button = go.GetComponent<Button>();
            var colors = button.colors;
            colors.highlightedColor = new Color(0.2f, 0.42f, 0.26f, 1f);
            colors.pressedColor = new Color(0.08f, 0.18f, 0.12f, 1f);
            colors.disabledColor = new Color(0.12f, 0.16f, 0.13f, 0.55f);
            button.colors = colors;
            if (onClick != null)
            {
                button.onClick.AddListener(onClick);
            }

            CreateLabel(go.transform, "Label", caption, fontSize, FontStyle.Normal, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter, Color.white);
            return button;
        }

        public static InputField CreateInput(Transform parent, string name, string placeholder, Vector2 anchorMin, Vector2 anchorMax)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(InputField));
            go.transform.SetParent(parent, false);
            Stretch(go.GetComponent<RectTransform>(), anchorMin, anchorMax);
            go.GetComponent<Image>().color = new Color(0.08f, 0.14f, 0.11f, 0.96f);

            var text = CreateLabel(go.transform, "Text", string.Empty, 26, FontStyle.Normal,
                new Vector2(0.04f, 0.1f), new Vector2(0.96f, 0.9f), TextAnchor.MiddleLeft, Color.white);
            var hint = CreateLabel(go.transform, "Placeholder", placeholder, 24, FontStyle.Italic,
                new Vector2(0.04f, 0.1f), new Vector2(0.96f, 0.9f), TextAnchor.MiddleLeft, new Color(0.7f, 0.76f, 0.7f));

            var input = go.GetComponent<InputField>();
            input.textComponent = text;
            input.placeholder = hint;
            input.characterLimit = 28;
            return input;
        }

        public static Canvas CreateCanvas(string name)
        {
            var canvasGo = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        static void Stretch(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax)
        {
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
