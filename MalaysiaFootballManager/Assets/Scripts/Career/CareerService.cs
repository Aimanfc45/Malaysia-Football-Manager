using System;
using UnityEngine;

namespace MalaysiaFootballManager.Career
{
    public static class CareerService
    {
        const string SaveKey = "MFM_CAREER_SAVE_V1";

        public static CareerSave Current { get; private set; }

        public static bool HasSave => PlayerPrefs.HasKey(SaveKey);

        public static CareerSave StartNewCareer(string coachName, TeamData selectedTeam)
        {
            Current = CareerCatalog.CreateNewVillageCareer(coachName, selectedTeam);
            Persist();
            return Current;
        }

        public static CareerSave Load()
        {
            if (!HasSave)
            {
                Current = null;
                return null;
            }

            var json = PlayerPrefs.GetString(SaveKey, string.Empty);
            Current = string.IsNullOrEmpty(json) ? null : JsonUtility.FromJson<CareerSave>(json);
            return Current;
        }

        public static bool Persist()
        {
            if (Current == null)
            {
                return false;
            }

            Current.lastSavedUtc = DateTime.UtcNow.ToString("o");
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(Current));
            PlayerPrefs.Save();
            return true;
        }

        public static string LastSavedDisplay()
        {
            if (Current == null || string.IsNullOrEmpty(Current.lastSavedUtc))
            {
                return "Belum disimpan";
            }

            if (!DateTime.TryParse(Current.lastSavedUtc, null, System.Globalization.DateTimeStyles.RoundtripKind, out var utc))
            {
                return Current.lastSavedUtc;
            }

            var local = utc.ToLocalTime();
            return local.ToString("dd/MM/yyyy HH:mm");
        }

        public static void Clear()
        {
            Current = null;
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.Save();
        }
    }
}
