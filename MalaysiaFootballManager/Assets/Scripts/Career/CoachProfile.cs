using System;
using UnityEngine;

namespace MalaysiaFootballManager.Career
{
    [Serializable]
    public class CoachProfile
    {
        public string coachName = "Jurulatih Baru";

        [Tooltip("0-100. Village coaches start almost unknown.")]
        [Range(0, 100)]
        public int reputation = 5;

        public int seasonsManaged;
        public int matchesWon;
        public int matchesDrawn;
        public int matchesLost;

        public int MatchesPlayed => matchesWon + matchesDrawn + matchesLost;

        public void ApplyMatchResult(bool won, bool drawn)
        {
            if (won)
            {
                matchesWon++;
                reputation = Mathf.Clamp(reputation + 2, 0, 100);
            }
            else if (drawn)
            {
                matchesDrawn++;
                reputation = Mathf.Clamp(reputation + 1, 0, 100);
            }
            else
            {
                matchesLost++;
                reputation = Mathf.Clamp(reputation - 1, 0, 100);
            }
        }
    }
}
