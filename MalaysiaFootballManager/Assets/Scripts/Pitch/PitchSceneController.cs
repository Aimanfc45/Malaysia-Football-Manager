using MalaysiaFootballManager.Career;
using MalaysiaFootballManager.Core;
using MalaysiaFootballManager.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MalaysiaFootballManager.Pitch
{
    public sealed class PitchSceneController : MonoBehaviour
    {
        Text statusLabel;

        void Start()
        {
            CareerService.Load();
            BuildOverlay();
        }

        void BuildOverlay()
        {
            EnsureEventSystem();
            var canvas = UiFactory.CreateCanvas("PitchHud");

            var save = CareerService.Current;
            string subtitle = save == null
                ? "Padang latihan kampung  ·  seret untuk putar kamera"
                : $"{save.coach.coachName}  ·  {save.team.teamName}  ·  {save.league.leagueName}  ·  Reputasi {save.coach.reputation}";

            UiFactory.CreateLabel(canvas.transform, "PitchTitle", "Malaysia Football Manager", 34, FontStyle.Bold,
                new Vector2(0.04f, 0.88f), new Vector2(0.62f, 0.97f), TextAnchor.MiddleLeft, Color.white);
            statusLabel = UiFactory.CreateLabel(canvas.transform, "PitchSubtitle", subtitle, 22, FontStyle.Normal,
                new Vector2(0.04f, 0.81f), new Vector2(0.70f, 0.88f), TextAnchor.MiddleLeft, new Color(0.92f, 0.86f, 0.62f));

            UiFactory.CreateButton(canvas.transform, "BackButton", "Kembali ke Menu",
                new Vector2(0.74f, 0.88f), new Vector2(0.96f, 0.96f),
                () => SceneManager.LoadScene(SceneNames.MainMenu), 22);

            if (save != null)
            {
                UiFactory.CreateButton(canvas.transform, "SaveButton", "Simpan Kerjaya",
                    new Vector2(0.74f, 0.79f), new Vector2(0.96f, 0.87f), OnManualSave, 22);
            }

            UiFactory.CreateLabel(canvas.transform, "CameraHint", "Kamera: seret / WASD untuk putar, cubit atau roda tetikus untuk zum", 18, FontStyle.Normal,
                new Vector2(0.04f, 0.12f), new Vector2(0.70f, 0.18f), TextAnchor.MiddleLeft, Color.white);

            UiFactory.CreateButton(canvas.transform, "YawLeft", "Putar Kiri", new Vector2(0.04f, 0.04f), new Vector2(0.18f, 0.11f),
                () => PitchCameraRig.Instance?.OrbitYaw(-12f), 18);
            UiFactory.CreateButton(canvas.transform, "YawRight", "Putar Kanan", new Vector2(0.19f, 0.04f), new Vector2(0.33f, 0.11f),
                () => PitchCameraRig.Instance?.OrbitYaw(12f), 18);
            UiFactory.CreateButton(canvas.transform, "ZoomIn", "Zum Masuk", new Vector2(0.34f, 0.04f), new Vector2(0.48f, 0.11f),
                () => PitchCameraRig.Instance?.Zoom(-6f), 18);
            UiFactory.CreateButton(canvas.transform, "ZoomOut", "Zum Keluar", new Vector2(0.49f, 0.04f), new Vector2(0.63f, 0.11f),
                () => PitchCameraRig.Instance?.Zoom(6f), 18);
            UiFactory.CreateButton(canvas.transform, "ResetCam", "Set Semula", new Vector2(0.64f, 0.04f), new Vector2(0.78f, 0.11f),
                () => PitchCameraRig.Instance?.ResetView(), 18);
        }

        void OnManualSave()
        {
            if (CareerService.Current == null)
            {
                return;
            }

            CareerService.Persist();
            if (statusLabel != null && CareerService.Current != null)
            {
                var save = CareerService.Current;
                statusLabel.text =
                    $"{save.coach.coachName}  ·  {save.team.teamName}  ·  {save.league.leagueName}  ·  Reputasi {save.coach.reputation}  ·  Disimpan {CareerService.LastSavedDisplay()}";
            }
        }

        static void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }
    }
}
