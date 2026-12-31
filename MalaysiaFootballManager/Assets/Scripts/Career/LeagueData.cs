using System;
using UnityEngine;

namespace MalaysiaFootballManager.Career
{
    [Serializable]
    public class LeagueData
    {
        public LeagueLevel level = LeagueLevel.LigaKampung;
        public string leagueName = "Liga Kampung";
        public string regionName = "Daerah Petaling";

        [Tooltip("Winner prize in Ringgit before negotiation.")]
        public int basePrizePoolRinggit = 300;

        [Tooltip("0-1. Village prizes are usually bargained down.")]
        [Range(0f, 1f)]
        public float prizeNegotiationPressure = 0.85f;

        public bool broadcastsAvailable;
        [Range(0f, 1f)]
        public float broadcastChance = 0.02f;

        [Tooltip("0-1. Higher means sponsors are harder to sign.")]
        [Range(0f, 1f)]
        public float sponsorshipDifficulty = 0.95f;

        public int promotionReputationRequired = 18;
        public int promotionFinishRequired = 2;
    }
}
