using UnityEngine;

namespace MalaysiaFootballManager.Career
{
    public static class CareerService
    {
        const string SaveKey = "MFM_CAREER_SAVE_V1";

        public static CareerSave Current { get; private set; }

        public static bool HasSave => PlayerPrefs.HasKey(SaveKey);

        public static CareerSave StartNewCareer(string coachName)
        {
            Current = CareerCatalog.CreateNewVillageCareer(coachName);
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

        public static void Persist()
        {
            if (Current == null)
            {
                return;
            }

            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(Current));
            PlayerPrefs.Save();
        }

        public static void Clear()
        {
            Current = null;
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.Save();
        }
    }
}
