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
        Text messageLabel;
        Button continueButton;
        Button saveButton;
        GameObject menuRoot;
        GameObject wizardRoot;
        InputField coachNameInput;
        Text selectedTeamLabel;
        TeamData pendingTeam;
        int pendingTeamIndex;

        void Start()
        {
            CareerService.Load();
            BuildUi();
            ShowMenu();
            RefreshStatus();
        }

        void BuildUi()
        {
            EnsureEventSystem();
            var canvas = UiFactory.CreateCanvas("MainMenuCanvas");
            var bg = UiFactory.CreatePanel(canvas.transform, "Backdrop", Vector2.zero, Vector2.one, new Color(0.04f, 0.09f, 0.07f, 0.72f));

            menuRoot = new GameObject("MenuRoot", typeof(RectTransform));
            menuRoot.transform.SetParent(bg, false);
            StretchFull(menuRoot.GetComponent<RectTransform>());

            UiFactory.CreatePanel(menuRoot.transform, "GoldRule", new Vector2(0.08f, 0.78f), new Vector2(0.42f, 0.785f), new Color(0.83f, 0.69f, 0.32f, 1f));
            UiFactory.CreateLabel(menuRoot.transform, "Title", "Malaysia Football Manager", 64, FontStyle.Bold,
                new Vector2(0.08f, 0.78f), new Vector2(0.92f, 0.93f), TextAnchor.MiddleLeft, Color.white);
            UiFactory.CreateLabel(menuRoot.transform, "Tagline", "Kerjaya jurulatih dari liga kampung ke pentas dunia", 26, FontStyle.Normal,
                new Vector2(0.08f, 0.71f), new Vector2(0.9f, 0.78f), TextAnchor.MiddleLeft, new Color(0.86f, 0.9f, 0.84f));

            UiFactory.CreateButton(menuRoot.transform, "NewCareer", "Kerjaya Baru", new Vector2(0.08f, 0.58f), new Vector2(0.38f, 0.67f), ShowNewCareerWizard);
            continueButton = UiFactory.CreateButton(menuRoot.transform, "Continue", "Sambung Kerjaya", new Vector2(0.08f, 0.47f), new Vector2(0.38f, 0.56f), OnContinue);
            UiFactory.CreateButton(menuRoot.transform, "ViewPitch", "Lihat Padang", new Vector2(0.08f, 0.36f), new Vector2(0.38f, 0.45f), OnViewPitch);
            saveButton = UiFactory.CreateButton(menuRoot.transform, "SaveCareer", "Simpan Kerjaya", new Vector2(0.08f, 0.25f), new Vector2(0.38f, 0.34f), OnManualSave);
            UiFactory.CreateButton(menuRoot.transform, "Quit", "Keluar", new Vector2(0.08f, 0.14f), new Vector2(0.38f, 0.23f), OnQuit);

            var card = UiFactory.CreatePanel(menuRoot.transform, "CareerCard", new Vector2(0.48f, 0.18f), new Vector2(0.92f, 0.66f), new Color(0.07f, 0.13f, 0.1f, 0.92f));
            UiFactory.CreateLabel(card.transform, "CardTitle", "Status Kerjaya", 28, FontStyle.Bold,
                new Vector2(0.06f, 0.82f), new Vector2(0.94f, 0.96f), TextAnchor.MiddleLeft, new Color(0.83f, 0.69f, 0.32f));
            statusLabel = UiFactory.CreateLabel(card.transform, "CardBody", string.Empty, 22, FontStyle.Normal,
                new Vector2(0.06f, 0.08f), new Vector2(0.94f, 0.80f), TextAnchor.UpperLeft, Color.white);

            messageLabel = UiFactory.CreateLabel(menuRoot.transform, "Message", string.Empty, 20, FontStyle.Normal,
                new Vector2(0.08f, 0.05f), new Vector2(0.92f, 0.12f), TextAnchor.MiddleLeft, new Color(0.92f, 0.86f, 0.62f));

            BuildWizard(bg);
        }

        void BuildWizard(Transform parent)
        {
            wizardRoot = new GameObject("NewCareerWizard", typeof(RectTransform));
            wizardRoot.transform.SetParent(parent, false);
            StretchFull(wizardRoot.GetComponent<RectTransform>());
            UiFactory.CreatePanel(wizardRoot.transform, "WizardPanel", new Vector2(0.12f, 0.10f), new Vector2(0.88f, 0.90f), new Color(0.06f, 0.11f, 0.09f, 0.96f));

            UiFactory.CreateLabel(wizardRoot.transform, "WizardTitle", "Kerjaya Baru", 40, FontStyle.Bold,
                new Vector2(0.16f, 0.80f), new Vector2(0.84f, 0.88f), TextAnchor.MiddleLeft, Color.white);
            UiFactory.CreateLabel(wizardRoot.transform, "NameLabel", "Nama jurulatih", 22, FontStyle.Normal,
                new Vector2(0.16f, 0.73f), new Vector2(0.84f, 0.79f), TextAnchor.MiddleLeft, new Color(0.86f, 0.9f, 0.84f));
            coachNameInput = UiFactory.CreateInput(wizardRoot.transform, "CoachName", "Contoh: Aiman Hakim",
                new Vector2(0.16f, 0.65f), new Vector2(0.84f, 0.73f));

            UiFactory.CreateLabel(wizardRoot.transform, "TeamLabel", "Pilih pasukan liga kampung", 22, FontStyle.Normal,
                new Vector2(0.16f, 0.58f), new Vector2(0.84f, 0.64f), TextAnchor.MiddleLeft, new Color(0.86f, 0.9f, 0.84f));

            var teams = CareerCatalog.VillageTeams;
            for (int i = 0; i < teams.Count; i++)
            {
                int index = i;
                int col = i % 2;
                int row = i / 2;
                float x0 = 0.16f + col * 0.35f;
                float y1 = 0.56f - row * 0.11f;
                float y0 = y1 - 0.09f;
                var team = teams[i];
                UiFactory.CreateButton(wizardRoot.transform, $"Team_{i}", $"{team.teamName}\n{team.kampungName}, {team.negeri}  ·  RM {team.financesRinggit}",
                    new Vector2(x0, y0), new Vector2(x0 + 0.33f, y1), () => SelectTeam(index), 18);
            }

            selectedTeamLabel = UiFactory.CreateLabel(wizardRoot.transform, "SelectedTeam", string.Empty, 20, FontStyle.Normal,
                new Vector2(0.16f, 0.20f), new Vector2(0.84f, 0.26f), TextAnchor.MiddleLeft, new Color(0.92f, 0.86f, 0.62f));

            UiFactory.CreateButton(wizardRoot.transform, "StartCareer", "Mulakan Kerjaya", new Vector2(0.16f, 0.12f), new Vector2(0.48f, 0.19f), ConfirmNewCareer);
            UiFactory.CreateButton(wizardRoot.transform, "CancelCareer", "Batal", new Vector2(0.52f, 0.12f), new Vector2(0.84f, 0.19f), ShowMenu);
            SelectTeam(0);
        }

        void ShowMenu()
        {
            if (menuRoot != null)
            {
                menuRoot.SetActive(true);
            }

            if (wizardRoot != null)
            {
                wizardRoot.SetActive(false);
            }
        }

        void ShowNewCareerWizard()
        {
            menuRoot.SetActive(false);
            wizardRoot.SetActive(true);
            coachNameInput.text = string.Empty;
            SelectTeam(0);
            SetMessage(string.Empty);
        }

        void SelectTeam(int index)
        {
            pendingTeamIndex = Mathf.Clamp(index, 0, CareerCatalog.VillageTeams.Count - 1);
            pendingTeam = CareerCatalog.CloneTeam(CareerCatalog.VillageTeams[pendingTeamIndex]);
            selectedTeamLabel.text =
                $"Dipilih: {pendingTeam.teamName}  ·  Kekuatan {pendingTeam.squadStrength}  ·  Wang RM {pendingTeam.financesRinggit}";
        }

        void ConfirmNewCareer()
        {
            var coachName = coachNameInput != null ? coachNameInput.text : string.Empty;
            if (string.IsNullOrWhiteSpace(coachName))
            {
                selectedTeamLabel.text = "Sila masukkan nama jurulatih.";
                return;
            }

            CareerService.StartNewCareer(coachName, pendingTeam);
            ShowMenu();
            RefreshStatus();
            SetMessage("Kerjaya baharu disimpan secara automatik.");
        }

        void OnContinue()
        {
            var save = CareerService.Load();
            if (save == null)
            {
                RefreshStatus();
                SetMessage("Tiada simpanan dijumpai. Mulakan Kerjaya Baru dahulu.");
                return;
            }

            SceneManager.LoadScene(SceneNames.FootballPitch);
        }

        void OnViewPitch()
        {
            SceneManager.LoadScene(SceneNames.FootballPitch);
        }

        void OnManualSave()
        {
            if (CareerService.Current == null && CareerService.Load() == null)
            {
                SetMessage("Tiada kerjaya aktif untuk disimpan.");
                RefreshStatus();
                return;
            }

            if (CareerService.Persist())
            {
                RefreshStatus();
                SetMessage("Kerjaya disimpan.");
            }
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
                continueButton.interactable = hasSave || CareerService.HasSave;
            }

            if (saveButton != null)
            {
                saveButton.interactable = hasSave || CareerService.HasSave;
            }

            if (statusLabel == null)
            {
                return;
            }

            if (!hasSave)
            {
                statusLabel.text =
                    "Belum ada kerjaya aktif.\n\n" +
                    "Tekan Kerjaya Baru untuk masukkan nama jurulatih dan pilih pasukan kampung. " +
                    "Kerjaya bermula dengan reputasi rendah dan wang yang sedikit.";
                return;
            }

            statusLabel.text =
                $"Jurulatih: {save.coach.coachName}\n" +
                $"Reputasi: {save.coach.reputation} / 100\n" +
                $"Pasukan: {save.team.teamName}\n" +
                $"Kampung: {save.team.kampungName}, {save.team.negeri}\n" +
                $"Kekuatan skuad: {save.team.squadStrength}\n" +
                $"Penyokong: {save.team.fanSupport}\n" +
                $"Liga: {save.league.leagueName}\n" +
                $"Wang kelab: RM {save.team.financesRinggit}\n" +
                $"Hadiah asas: RM {save.league.basePrizePoolRinggit}\n" +
                $"Kesukaran penaja: {Mathf.RoundToInt(save.league.sponsorshipDifficulty * 100f)}%\n" +
                $"Peluang siaran: {Mathf.RoundToInt(save.league.broadcastChance * 100f)}%\n" +
                $"Musim {save.season}  ·  Minggu {save.week}\n" +
                $"Simpanan terakhir: {CareerService.LastSavedDisplay()}";
        }

        void SetMessage(string text)
        {
            if (messageLabel != null)
            {
                messageLabel.text = text;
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

        static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
