using System;
using UnityEngine;

namespace ShatterSurge
{
    public enum GamePhase
    {
        MainMenu,
        Playing,
        Paused,
        ReviveOffer,
        WatchingAd,
        GameOver
    }

    public enum GameMode
    {
        Classic = 0,
        DailyChallenge = 1,
        MultiplayerDuel = 2
    }

    public enum GraphicsQuality
    {
        Low = 0,
        Medium = 1,
        High = 2
    }

    public enum LeagueTier
    {
        Bronze = 0,
        Silver = 1,
        Gold = 2,
        Diamond = 3,
        Apex = 4
    }

    public enum LeaderboardTab
    {
        Global = 0,
        Daily = 1,
        Arena = 2
    }

    public enum ObstacleKind
    {
        CrystalPrism,
        GlassPane,
        NumberedBlock,
        MovingGate,
        ObsidianPillar,
        PowerUpOrb,
        GoldenPrism,
        ExplosiveCube,
        RotatingBarrier,
        BossCore,
        BossShield
    }

    public enum PowerUpKind
    {
        None,
        Piercing,
        SlowMo,
        MegaBall,
        SplitShot
    }

    public enum BallSkinId
    {
        ClassicSteel = 0,
        PlasmaCyan = 1,
        SolarGold = 2,
        EmeraldCore = 3,
        FrostDiamond = 4,
        CrimsonNova = 5,
        VoidPrism = 6,
        ApexRainbow = 7
    }

    public enum UpgradeId
    {
        StartingBalls = 0,
        CriticalChance = 1,
        PrismLuck = 2,
        PowerDuration = 3,
        CrashArmor = 4
    }

    public enum AchievementId
    {
        FirstBoss = 0,
        Reach1000m = 1,
        StreakX5 = 2,
        ChainMaster = 3,
        FeverRush = 4,
        SkinCollector = 5,
        MaxUpgrade = 6,
        ReviveClutch = 7
    }

    public enum GameLanguage
    {
        TR = 0,
        EN = 1
    }

    public enum MissionType
    {
        ShatterObjects,
        ReachDistance,
        DestroyNumberedBlocks,
        ReachMultiplier,
        DefeatBosses,
        TriggerFever,
        TriggerExplosions
    }

    [Serializable]
    public class ZonePalette
    {
        public string NameTR;
        public string NameEN;
        public Color SkyFogColor;
        public Color TunnelWallColor;
        public Color TunnelRingColor;
        public Color AccentGlowColor;
        public Color GlassTint;
        public Color BlockLowHpColor;
        public Color BlockHighHpColor;
    }

    [Serializable]
    public class SkinDefinition
    {
        public BallSkinId Id;
        public string NameTR;
        public string NameEN;
        public int ShardCost;
        public Color PrimaryColor;
        public Color EmissiveColor;
        public Color TrailColor;
        public bool IsAnimatedRainbow;
    }

    [Serializable]
    public class UpgradeDefinition
    {
        public UpgradeId Id;
        public string NameTR;
        public string NameEN;
        public string DescTR;
        public string DescEN;
        public int MaxLevel;
        public int BaseCost;
        public int CostStep;
    }

    [Serializable]
    public class AchievementDefinition
    {
        public AchievementId Id;
        public string TitleTR;
        public string TitleEN;
        public string DescTR;
        public string DescEN;
        public int RewardShards;
    }

    [Serializable]
    public class MissionDefinition
    {
        public string Id;
        public string DescTR;
        public string DescEN;
        public int TargetCount;
        public int RewardShards;
        public MissionType Type;
    }

    public struct ActiveMissionSlot
    {
        public int SlotIndex;
        public int MissionIndex;
        public int Progress;
    }

    public struct DifficultySnapshot
    {
        public float Speed;
        public float WaveSpacing;
        public int MinBlockHp;
        public int MaxBlockHp;
        public int PrismRewardBalls;
        public float MovingGateSpeed;
        public int ZoneIndex;
        public float EntropyFactor;
    }

    public struct RunSummary
    {
        public int Score;
        public int BestScore;
        public bool IsNewRecord;
        public float DistanceMeters;
        public int TotalShatters;
        public int ShardsEarned;
        public int RevivesUsed;
        public int BossesDefeated;
        public int XpEarned;
        public int NewLevel;
        public bool LeveledUp;
        public GameMode Mode;
        public int DailyChallengeBest;
        public string DeathReasonKey;
        public bool IsDuel;
        public bool DuelWon;
        public string RivalName;
        public int RivalScore;
        public int EloDelta;
        public int NewElo;
    }
}
