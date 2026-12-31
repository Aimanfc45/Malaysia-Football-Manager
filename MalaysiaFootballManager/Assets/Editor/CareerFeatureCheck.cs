using System;
using MalaysiaFootballManager.Career;
using UnityEditor;
using UnityEngine;

namespace MalaysiaFootballManager.EditorTools
{
    public static class CareerFeatureCheck
    {
        public static void Run()
        {
            var previousSave = CareerService.HasSave ? PlayerPrefs.GetString("MFM_CAREER_SAVE_V1", string.Empty) : null;
            CareerService.Clear();
            try
            {
                RunChecks();
            }
            finally
            {
                if (!string.IsNullOrEmpty(previousSave))
                {
                    PlayerPrefs.SetString("MFM_CAREER_SAVE_V1", previousSave);
                    PlayerPrefs.Save();
                    CareerService.Load();
                }
                else
                {
                    CareerService.Clear();
                }
            }
        }

        static void RunChecks()
        {
            if (CareerCatalog.VillageTeams.Count < 4)
            {
                Fail("Expected at least 4 village teams.");
            }

            if (CareerService.Load() != null)
            {
                Fail("Save should be empty after Clear().");
            }

            var team = CareerCatalog.VillageTeams[2];
            var created = CareerService.StartNewCareer("Aiman Hakim", team);
            if (created == null || CareerService.Current == null)
            {
                Fail("New career was not created.");
            }

            if (created.coach.coachName != "Aiman Hakim")
            {
                Fail("Coach name was not stored.");
            }

            if (created.team.teamName != team.teamName)
            {
                Fail("Selected village team was not stored.");
            }

            if (created.coach.reputation > 10)
            {
                Fail("New career reputation should stay low.");
            }

            if (created.team.financesRinggit > 1500)
            {
                Fail("New career funds should stay small.");
            }

            if (string.IsNullOrEmpty(created.lastSavedUtc))
            {
                Fail("Auto-save did not stamp the new career.");
            }

            CareerService.Current.week = 3;
            if (!CareerService.Persist())
            {
                Fail("Manual save failed.");
            }

            var loaded = CareerService.Load();
            if (loaded == null || loaded.coach.coachName != "Aiman Hakim" || loaded.week != 3)
            {
                Fail("Continue/load did not restore the saved career.");
            }

            Debug.Log("Career feature check passed.");
        }

        static void Fail(string message)
        {
            Debug.LogError(message);
            throw new Exception(message);
        }
    }
}
