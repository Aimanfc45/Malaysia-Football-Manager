using System.Collections.Generic;

namespace MalaysiaFootballManager.Career
{
    public static class CareerCatalog
    {
        public static IReadOnlyList<TeamData> VillageTeams { get; } = new[]
        {
            CreateTeam("Kelab Kampung Seri Maju", "Kampung Seri Maju", "Selangor", 28, 850, 18, 4),
            CreateTeam("Kilat Kampung Padang Jawa", "Kampung Padang Jawa", "Selangor", 26, 720, 16, 3),
            CreateTeam("Perwira Kampung Baru", "Kampung Baru", "Perak", 30, 910, 20, 5),
            CreateTeam("Sri Tanjung FC", "Kampung Tanjung", "Kedah", 25, 640, 15, 3),
            CreateTeam("Harimau Kampung Melayu", "Kampung Melayu", "Johor", 29, 880, 19, 4),
            CreateTeam("Bintang Desa Pantai", "Desa Pantai", "Kelantan", 24, 590, 14, 2)
        };

        public static CareerSave CreateNewVillageCareer(string coachName, TeamData selectedTeam)
        {
            var team = CloneTeam(selectedTeam ?? VillageTeams[0]);
            var save = new CareerSave
            {
                season = 1,
                week = 1,
                coach = new CoachProfile
                {
                    coachName = string.IsNullOrWhiteSpace(coachName) ? "Jurulatih Baru" : coachName.Trim(),
                    reputation = 5
                },
                team = team,
                league = CreateLeague(LeagueLevel.LigaKampung)
            };
            return save;
        }

        public static LeagueData CreateLeague(LeagueLevel level)
        {
            switch (level)
            {
                case LeagueLevel.LigaDaerah:
                    return new LeagueData
                    {
                        level = level,
                        leagueName = "Liga Daerah",
                        regionName = "Daerah Petaling",
                        basePrizePoolRinggit = 1200,
                        prizeNegotiationPressure = 0.6f,
                        broadcastsAvailable = false,
                        broadcastChance = 0.05f,
                        sponsorshipDifficulty = 0.8f,
                        promotionReputationRequired = 32,
                        promotionFinishRequired = 2
                    };
                case LeagueLevel.LigaNegeri:
                    return new LeagueData
                    {
                        level = level,
                        leagueName = "Liga Negeri",
                        regionName = "Selangor",
                        basePrizePoolRinggit = 5000,
                        prizeNegotiationPressure = 0.4f,
                        broadcastsAvailable = true,
                        broadcastChance = 0.12f,
                        sponsorshipDifficulty = 0.65f,
                        promotionReputationRequired = 48,
                        promotionFinishRequired = 2
                    };
                case LeagueLevel.LigaSemiPro:
                    return new LeagueData
                    {
                        level = level,
                        leagueName = "Liga A1 Semi-Pro",
                        regionName = "Malaysia",
                        basePrizePoolRinggit = 18000,
                        prizeNegotiationPressure = 0.25f,
                        broadcastsAvailable = true,
                        broadcastChance = 0.35f,
                        sponsorshipDifficulty = 0.45f,
                        promotionReputationRequired = 62,
                        promotionFinishRequired = 3
                    };
                case LeagueLevel.LigaSuperMalaysia:
                    return new LeagueData
                    {
                        level = level,
                        leagueName = "Liga Super Malaysia",
                        regionName = "Malaysia",
                        basePrizePoolRinggit = 75000,
                        prizeNegotiationPressure = 0.15f,
                        broadcastsAvailable = true,
                        broadcastChance = 0.7f,
                        sponsorshipDifficulty = 0.3f,
                        promotionReputationRequired = 78,
                        promotionFinishRequired = 4
                    };
                case LeagueLevel.LigaAsia:
                    return new LeagueData
                    {
                        level = level,
                        leagueName = "Liga Asia",
                        regionName = "AFC",
                        basePrizePoolRinggit = 250000,
                        prizeNegotiationPressure = 0.08f,
                        broadcastsAvailable = true,
                        broadcastChance = 0.9f,
                        sponsorshipDifficulty = 0.2f,
                        promotionReputationRequired = 90,
                        promotionFinishRequired = 4
                    };
                case LeagueLevel.WorldLeague:
                    return new LeagueData
                    {
                        level = level,
                        leagueName = "World League",
                        regionName = "Antarabangsa",
                        basePrizePoolRinggit = 1000000,
                        prizeNegotiationPressure = 0.05f,
                        broadcastsAvailable = true,
                        broadcastChance = 1f,
                        sponsorshipDifficulty = 0.12f,
                        promotionReputationRequired = 100,
                        promotionFinishRequired = 1
                    };
                default:
                    return new LeagueData
                    {
                        level = LeagueLevel.LigaKampung,
                        leagueName = "Liga Kampung",
                        regionName = "Mukim Setempat",
                        basePrizePoolRinggit = 300,
                        prizeNegotiationPressure = 0.85f,
                        broadcastsAvailable = false,
                        broadcastChance = 0.02f,
                        sponsorshipDifficulty = 0.95f,
                        promotionReputationRequired = 18,
                        promotionFinishRequired = 2
                    };
            }
        }

        public static bool CanPromote(CareerSave save, int leagueFinish)
        {
            if (save == null || save.league.level == LeagueLevel.WorldLeague)
            {
                return false;
            }

            return save.coach.reputation >= save.league.promotionReputationRequired
                   && leagueFinish > 0
                   && leagueFinish <= save.league.promotionFinishRequired;
        }

        public static void Promote(CareerSave save)
        {
            if (save == null || save.league.level == LeagueLevel.WorldLeague)
            {
                return;
            }

            var next = (LeagueLevel)((int)save.league.level + 1);
            save.league = CreateLeague(next);
            save.coach.reputation = UnityEngine.Mathf.Clamp(save.coach.reputation + 6, 0, 100);
            save.team.squadStrength = UnityEngine.Mathf.Clamp(save.team.squadStrength + 8, 1, 100);
            save.team.fanSupport = UnityEngine.Mathf.Clamp(save.team.fanSupport + 10, 0, 100);
            save.team.sponsorAppeal = UnityEngine.Mathf.Clamp(save.team.sponsorAppeal + 8, 0, 100);
        }

        public static TeamData CloneTeam(TeamData source)
        {
            return new TeamData
            {
                teamName = source.teamName,
                kampungName = source.kampungName,
                negeri = source.negeri,
                squadStrength = source.squadStrength,
                financesRinggit = source.financesRinggit,
                fanSupport = source.fanSupport,
                sponsorAppeal = source.sponsorAppeal,
                hasTitleSponsor = source.hasTitleSponsor,
                sponsorName = source.sponsorName
            };
        }

        static TeamData CreateTeam(string teamName, string kampung, string negeri, int strength, int finances, int fans, int sponsorAppeal)
        {
            return new TeamData
            {
                teamName = teamName,
                kampungName = kampung,
                negeri = negeri,
                squadStrength = strength,
                financesRinggit = finances,
                fanSupport = fans,
                sponsorAppeal = sponsorAppeal,
                hasTitleSponsor = false,
                sponsorName = string.Empty
            };
        }
    }
}
