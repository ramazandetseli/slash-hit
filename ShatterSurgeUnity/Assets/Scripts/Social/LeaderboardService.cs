using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShatterSurge
{
    public struct LeaderboardEntry
    {
        public int Rank;
        public string PlayerName;
        public int AvatarIndex;
        public int Score;
        public LeagueTier League;
        public bool IsLocalPlayer;
    }

    public interface ILeaderboardBackend
    {
        List<LeaderboardEntry> GetEntries(LeaderboardTab tab, int maxCount, out LeaderboardEntry localEntry);
        void SubmitScore(LeaderboardTab tab, int score);
    }

    public class LocalHybridLeaderboardBackend : ILeaderboardBackend
    {
        private static readonly string[] RivalNames = new string[]
        {
            "Kaan_TR", "MertNova", "SelinX", "AresPulse", "EgeKristal",
            "ZeynepPro", "BoraSurge", "DenizVortex", "Emirhan99", "LinaFrost",
            "Taha_GG", "IremPrism", "OnurBlast", "Maya_Ace", "CanerApex",
            "NehirStar", "BurakWave", "EceSpark", "KeremTitan", "DefneCore",
            "Yusuf_34", "SudeFlash", "ArdaVoid", "ElifLaser", "BarisKing",
            "CemDrift", "MelisArc", "AlperBeam", "DilaraZen", "TunaShock",
            "OzanPrime", "AdaCrystal", "Gokhan_10", "AsliGlow", "KuzeyWind",
            "BuseOrbit", "ErenSonic", "NisaFlare", "UmutStrike", "YagmurSky",
            "BatuhanVIP", "PinarNeon", "FurkanBolt", "CerenHalo", "TolgaStorm",
            "BerkayEdge", "SilaRuby", "RuzgarJet", "KivancPro", "HakanZero"
        };

        public List<LeaderboardEntry> GetEntries(LeaderboardTab tab, int maxCount, out LeaderboardEntry localEntry)
        {
            List<LeaderboardEntry> pool = new List<LeaderboardEntry>(52);
            int seed = tab == LeaderboardTab.Daily ? GameConfig.GetTodaySeedKey() : (tab == LeaderboardTab.Arena ? 777123 : 424242);
            System.Random rng = new System.Random(seed);

            int count = tab == LeaderboardTab.Global ? 45 : 24;
            for (int i = 0; i < count; i++)
            {
                string name = RivalNames[(i * 7 + rng.Next(0, 5)) % RivalNames.Length];
                int avatar = (i + rng.Next(0, 6)) % SaveSystem.AvatarColors.Length;
                int scoreVal;

                if (tab == LeaderboardTab.Arena)
                {
                    scoreVal = 840 + Mathf.RoundToInt((float)Math.Pow(rng.NextDouble(), 1.35) * 1350f);
                }
                else if (tab == LeaderboardTab.Daily)
                {
                    scoreVal = 450 + Mathf.RoundToInt((float)Math.Pow(rng.NextDouble(), 1.6f) * 9500f);
                }
                else
                {
                    scoreVal = 650 + Mathf.RoundToInt((float)Math.Pow(rng.NextDouble(), 1.8f) * 18500f);
                }

                pool.Add(new LeaderboardEntry
                {
                    PlayerName = name,
                    AvatarIndex = avatar,
                    Score = scoreVal,
                    League = ComputeLeague(tab, scoreVal),
                    IsLocalPlayer = false
                });
            }

            int localScore = tab == LeaderboardTab.Arena ? SaveSystem.PvpElo
                           : (tab == LeaderboardTab.Daily ? SaveSystem.GetTodayDailyBest() : SaveSystem.BestScore);

            localEntry = new LeaderboardEntry
            {
                PlayerName = SaveSystem.PlayerName,
                AvatarIndex = SaveSystem.PlayerAvatarIndex,
                Score = localScore,
                League = ComputeLeague(tab, localScore),
                IsLocalPlayer = true
            };
            pool.Add(localEntry);

            pool.Sort((a, b) => b.Score.CompareTo(a.Score));

            for (int i = 0; i < pool.Count; i++)
            {
                LeaderboardEntry e = pool[i];
                e.Rank = i + 1;
                pool[i] = e;
                if (e.IsLocalPlayer) localEntry = e;
            }

            if (pool.Count > maxCount)
            {
                pool.RemoveRange(maxCount, pool.Count - maxCount);
            }
            return pool;
        }

        public void SubmitScore(LeaderboardTab tab, int score)
        {
            // Local scores are read directly from SaveSystem (BestScore, TodayDailyBest, PvpElo).
        }

        public static LeagueTier ComputeLeague(LeaderboardTab tab, int score)
        {
            if (tab == LeaderboardTab.Arena)
            {
                if (score >= 1750) return LeagueTier.Apex;
                if (score >= 1450) return LeagueTier.Diamond;
                if (score >= 1220) return LeagueTier.Gold;
                if (score >= 1060) return LeagueTier.Silver;
                return LeagueTier.Bronze;
            }
            else
            {
                if (score >= 12000) return LeagueTier.Apex;
                if (score >= 7000) return LeagueTier.Diamond;
                if (score >= 3500) return LeagueTier.Gold;
                if (score >= 1200) return LeagueTier.Silver;
                return LeagueTier.Bronze;
            }
        }
    }

#if UGS_LEADERBOARDS_ENABLED
    // To enable Unity Gaming Services Leaderboards:
    // 1. Install com.unity.services.leaderboards.
    // 2. Add UGS_LEADERBOARDS_ENABLED to Scripting Define Symbols.
    public class UgsLeaderboardBackend : ILeaderboardBackend
    {
        public List<LeaderboardEntry> GetEntries(LeaderboardTab tab, int maxCount, out LeaderboardEntry localEntry)
        {
            return new LocalHybridLeaderboardBackend().GetEntries(tab, maxCount, out localEntry);
        }
        public void SubmitScore(LeaderboardTab tab, int score) { /* LeaderboardsService.Instance.AddPlayerScoreAsync(...) */ }
    }
#endif

    public class LeaderboardService : MonoBehaviour
    {
        private ILeaderboardBackend _backend;

        public void Initialize(ILeaderboardBackend customBackend = null)
        {
            _backend = customBackend ?? new LocalHybridLeaderboardBackend();
        }

        public List<LeaderboardEntry> GetLeaderboard(LeaderboardTab tab, int maxCount, out LeaderboardEntry localEntry)
        {
            if (_backend == null) Initialize();
            return _backend.GetEntries(tab, maxCount, out localEntry);
        }

        public void SubmitRun(GameMode mode, int score, int elo)
        {
            if (_backend == null) Initialize();
            if (mode == GameMode.DailyChallenge)
            {
                _backend.SubmitScore(LeaderboardTab.Daily, score);
            }
            else if (mode == GameMode.MultiplayerDuel)
            {
                _backend.SubmitScore(LeaderboardTab.Arena, elo);
            }
            _backend.SubmitScore(LeaderboardTab.Global, score);
        }

        public static LeagueTier GetPlayerArenaLeague()
        {
            return LocalHybridLeaderboardBackend.ComputeLeague(LeaderboardTab.Arena, SaveSystem.PvpElo);
        }
    }
}
