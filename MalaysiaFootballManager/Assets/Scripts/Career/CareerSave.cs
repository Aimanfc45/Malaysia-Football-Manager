using System;

namespace MalaysiaFootballManager.Career
{
    [Serializable]
    public class CareerSave
    {
        public int saveVersion = 2;
        public int season = 1;
        public int week = 1;
        public string lastSavedUtc = string.Empty;
        public CoachProfile coach = new CoachProfile();
        public TeamData team = new TeamData();
        public LeagueData league = new LeagueData();

        public string SummaryLine()
        {
            return $"{coach.coachName}  |  {team.teamName}  |  {league.leagueName}  |  Reputasi {coach.reputation}";
        }
    }
}
