using System;
using UnityEngine;

namespace MalaysiaFootballManager.Career
{
    [Serializable]
    public class TeamData
    {
        public string teamName = "Kelab Kampung Seri Maju";
        public string kampungName = "Kampung Seri Maju";
        public string negeri = "Selangor";

        [Range(1, 100)]
        public int squadStrength = 28;

        [Tooltip("Club cash in Malaysian Ringgit.")]
        public int financesRinggit = 850;

        [Range(0, 100)]
        public int fanSupport = 18;

        [Tooltip("Village sides rarely attract sponsors.")]
        [Range(0, 100)]
        public int sponsorAppeal = 4;

        public bool hasTitleSponsor;
        public string sponsorName = string.Empty;
    }
}
