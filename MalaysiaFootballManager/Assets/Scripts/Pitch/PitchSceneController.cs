using MalaysiaFootballManager.Career;
using MalaysiaFootballManager.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MalaysiaFootballManager.Pitch
{
    public sealed class PitchSceneController : MonoBehaviour
    {
        void Start()
        {
            BuildOverlay();
        }

        void BuildOverlay()
        {
            EnsureEventSystem();

            var canvasGo = new GameObject("PitchHud", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            var save = CareerService.Current ?? CareerService.Load();
            string subtitle = save == null
                ? "Padang latihan kampung  ·  perlawanan penuh menyusul"
                : $"{save.team.teamName}  ·  {save.league.leagueName}  ·  Reputasi {save.coach.reputation}";

            CreateLabel(canvasGo.transform, "PitchTitle", "Malaysia Football Manager", 34, FontStyle.Bold,
                new Vector2(0.04f, 0.88f), new Vector2(0.7f, 0.97f), TextAnchor.MiddleLeft, Color.white);
            CreateLabel(canvasGo.transform, "PitchSubtitle", subtitle, 22, FontStyle.Normal,
                new Vector2(0.04f, 0.81f), new Vector2(0.78f, 0.88f), TextAnchor.MiddleLeft, new Color(0.92f, 0.86f, 0.62f));

            CreateButton(canvasGo.transform, "BackButton", "Kembali ke Menu",
                new Vector2(0.74f, 0.88f), new Vector2(0.96f, 0.96f),
                () => SceneManager.LoadScene(SceneNames.MainMenu));
        }

        static void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            DontDestroyOnLoad(es);
        }

        static void CreateLabel(Transform parent, string name, string text, int size, FontStyle style,
            Vector2 anchorMin, Vector2 anchorMax, TextAnchor align, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var label = go.GetComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (label.font == null)
            {
                label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            label.text = text;
            label.fontSize = size;
            label.fontStyle = style;
            label.alignment = align;
            label.color = color;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
        }

        static void CreateButton(Transform parent, string name, string caption, Vector2 anchorMin, Vector2 anchorMax, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = new Color(0.08f, 0.16f, 0.12f, 0.88f);
            var button = go.GetComponent<Button>();
            button.onClick.AddListener(onClick);

            var textGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            textGo.transform.SetParent(go.transform, false);
            var trt = textGo.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
            var label = textGo.GetComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            label.text = caption;
            label.alignment = TextAnchor.MiddleCenter;
            label.fontSize = 22;
            label.color = Color.white;
        }
    }
}
