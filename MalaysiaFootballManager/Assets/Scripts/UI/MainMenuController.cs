using MalaysiaFootballManager.Career;
using MalaysiaFootballManager.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MalaysiaFootballManager.UI
{
    public sealed class MainMenuController : MonoBehaviour
    {
        Text statusLabel;
        Button continueButton;

        void Start()
        {
            CareerService.Load();
            BuildUi();
            RefreshStatus();
        }

        void BuildUi()
        {
            EnsureEventSystem();

            var canvasGo = new GameObject("MainMenuCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            var bg = CreatePanel(canvasGo.transform, "Backdrop", Vector2.zero, Vector2.one, new Color(0.04f, 0.09f, 0.07f, 0.72f));
            CreatePanel(bg.transform, "GoldRule", new Vector2(0.08f, 0.78f), new Vector2(0.42f, 0.785f), new Color(0.83f, 0.69f, 0.32f, 1f));

            CreateLabel(bg.transform, "Title", "Malaysia Football Manager", 64, FontStyle.Bold,
                new Vector2(0.08f, 0.78f), new Vector2(0.92f, 0.93f), TextAnchor.MiddleLeft, Color.white);
            CreateLabel(bg.transform, "Tagline", "Kerjaya jurulatih dari liga kampung ke pentas dunia", 26, FontStyle.Normal,
                new Vector2(0.08f, 0.71f), new Vector2(0.9f, 0.78f), TextAnchor.MiddleLeft, new Color(0.86f, 0.9f, 0.84f));

            CreateMenuButton(bg.transform, "NewCareer", "Kerjaya Baru", new Vector2(0.08f, 0.56f), new Vector2(0.38f, 0.66f), OnNewCareer);
            continueButton = CreateMenuButton(bg.transform, "Continue", "Sambung Kerjaya", new Vector2(0.08f, 0.44f), new Vector2(0.38f, 0.54f), OnContinue);
            CreateMenuButton(bg.transform, "ViewPitch", "Lihat Padang", new Vector2(0.08f, 0.32f), new Vector2(0.38f, 0.42f), OnViewPitch);
            CreateMenuButton(bg.transform, "Quit", "Keluar", new Vector2(0.08f, 0.20f), new Vector2(0.38f, 0.30f), OnQuit);

            var card = CreatePanel(bg.transform, "CareerCard", new Vector2(0.48f, 0.20f), new Vector2(0.92f, 0.66f), new Color(0.07f, 0.13f, 0.1f, 0.92f));
            CreateLabel(card.transform, "CardTitle", "Status Kerjaya", 28, FontStyle.Bold,
                new Vector2(0.06f, 0.78f), new Vector2(0.94f, 0.94f), TextAnchor.MiddleLeft, new Color(0.83f, 0.69f, 0.32f));
            statusLabel = CreateLabel(card.transform, "CardBody", string.Empty, 24, FontStyle.Normal,
                new Vector2(0.06f, 0.08f), new Vector2(0.94f, 0.76f), TextAnchor.UpperLeft, Color.white);
            statusLabel.horizontalOverflow = HorizontalWrapMode.Wrap;
            statusLabel.verticalOverflow = VerticalWrapMode.Overflow;

            CreateLabel(bg.transform, "Footer", "Phase 1  ·  Android landscape  ·  URP HD", 18, FontStyle.Normal,
                new Vector2(0.08f, 0.04f), new Vector2(0.92f, 0.1f), TextAnchor.MiddleLeft, new Color(0.7f, 0.76f, 0.7f));
        }

        void OnNewCareer()
        {
            CareerService.StartNewCareer("Jurulatih Baru");
            RefreshStatus();
        }

        void OnContinue()
        {
            if (CareerService.Load() == null)
            {
                RefreshStatus();
                return;
            }

            SceneManager.LoadScene(SceneNames.FootballPitch);
        }

        void OnViewPitch()
        {
            SceneManager.LoadScene(SceneNames.FootballPitch);
        }

        void OnQuit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        void RefreshStatus()
        {
            var save = CareerService.Current;
            bool hasSave = save != null;
            if (continueButton != null)
            {
                continueButton.interactable = hasSave;
            }

            if (statusLabel == null)
            {
                return;
            }

            if (!hasSave)
            {
                statusLabel.text =
                    "Belum ada kerjaya.\n\n" +
                    "Mulakan di liga kampung. Hadiah kecil, penaja sukar, siaran jarang. " +
                    "Reputasi jurulatih dan keputusan musim menentukan kenaikan liga.";
                return;
            }

            statusLabel.text =
                $"Jurulatih: {save.coach.coachName}\n" +
                $"Reputasi: {save.coach.reputation} / 100\n" +
                $"Pasukan: {save.team.teamName}\n" +
                $"Kampung: {save.team.kampungName}, {save.team.negeri}\n" +
                $"Liga: {save.league.leagueName} ({save.league.level})\n" +
                $"Wang kelab: RM {save.team.financesRinggit}\n" +
                $"Hadiah asas: RM {save.league.basePrizePoolRinggit}\n" +
                $"Kesukaran penaja: {Mathf.RoundToInt(save.league.sponsorshipDifficulty * 100f)}%\n" +
                $"Peluang siaran: {Mathf.RoundToInt(save.league.broadcastChance * 100f)}%\n" +
                $"Musim {save.season}  ·  Minggu {save.week}";
        }

        static void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        static RectTransform CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = color;
            return rt;
        }

        static Text CreateLabel(Transform parent, string name, string text, int size, FontStyle style,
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
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            label.text = text;
            label.fontSize = size;
            label.fontStyle = style;
            label.alignment = align;
            label.color = color;
            return label;
        }

        static Button CreateMenuButton(Transform parent, string name, string caption, Vector2 anchorMin, Vector2 anchorMax, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = new Color(0.12f, 0.28f, 0.18f, 0.96f);
            var button = go.GetComponent<Button>();
            var colors = button.colors;
            colors.highlightedColor = new Color(0.2f, 0.42f, 0.26f, 1f);
            colors.pressedColor = new Color(0.08f, 0.18f, 0.12f, 1f);
            colors.disabledColor = new Color(0.12f, 0.16f, 0.13f, 0.55f);
            button.colors = colors;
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
            label.fontSize = 28;
            label.color = Color.white;
            return button;
        }
    }
}
