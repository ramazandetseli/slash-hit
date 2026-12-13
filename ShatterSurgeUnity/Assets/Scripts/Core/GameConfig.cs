using System;
using UnityEngine;

namespace ShatterSurge
{
    public static class GameConfig
    {
        public const int BaseStartingBalls = 25;
        public const int MaxRevivesPerRun = 2;
        public const int ReviveRewardBalls = 15;
        public const float ReviveShieldDuration = 3.0f;
        public const float ReviveSlowMoDuration = 2.5f;
        public const float ReviveSlowMoScale = 0.65f;
        public const float ReviveOfferDuration = 5.0f;
        public const float FireCooldownSeconds = 0.16f;
        public const float FeverFireCooldownSeconds = 0.085f;
        public const float ZoneLengthMeters = 250f;
        public const float CorridorHalfWidth = 3.2f;
        public const float CorridorHalfHeight = 2.4f;
        public const int FreeAdShardsReward = 25;
        public const int CheckpointAdBonusBalls = 10;
        public const int MissionSlotCount = 3;

        public static readonly int[] DailyLoginRewards = new int[]
        {
            20, 35, 50, 75, 100, 150, 300
        };

        public static int GetStartingBalls(int upgradeLevel)
        {
            return BaseStartingBalls + Mathf.Clamp(upgradeLevel, 0, 5) * 3;
        }

        public static float GetCritChance(int upgradeLevel)
        {
            return Mathf.Clamp(upgradeLevel, 0, 5) * 0.06f;
        }

        public static float GetGoldenPrismChance(int upgradeLevel)
        {
            return 0.06f + Mathf.Clamp(upgradeLevel, 0, 5) * 0.04f;
        }

        public static float GetPowerUpDuration(int upgradeLevel)
        {
            return 5.0f + Mathf.Clamp(upgradeLevel, 0, 5) * 1.2f;
        }

        public static float GetFeverDuration(int upgradeLevel)
        {
            return 6.0f + Mathf.Clamp(upgradeLevel, 0, 5) * 0.8f;
        }

        public static int GetCrashPenalty(int upgradeLevel)
        {
            return Mathf.Max(5, 10 - Mathf.Clamp(upgradeLevel, 0, 5));
        }

        public static int GetUpgradeCost(UpgradeId id, int currentLevel)
        {
            UpgradeDefinition def = GetUpgradeDefinition(id);
            if (currentLevel >= def.MaxLevel) return 0;
            // Smooth escalating cost: e.g. 25, 50, 85, 130, 190
            return def.BaseCost + currentLevel * def.CostStep + (currentLevel * currentLevel * 5);
        }

        public static int GetXpRequiredForLevel(int level)
        {
            int lv = Mathf.Max(1, level);
            return 120 + (lv - 1) * 70 + (lv - 1) * (lv - 1) * 10;
        }

        public static string GetRankTitle(int level, GameLanguage lang)
        {
            bool tr = lang == GameLanguage.TR;
            if (level >= 25) return tr ? "Efsanevi Kırıcı" : "Apex Shatterer";
            if (level >= 18) return tr ? "Elmas Komutan" : "Diamond Warden";
            if (level >= 12) return tr ? "Kristal Ustası" : "Prism Master";
            if (level >= 7) return tr ? "Fırtına Avcısı" : "Surge Striker";
            if (level >= 3) return tr ? "Cam Kıran" : "Glass Breaker";
            return tr ? "Çaylak" : "Rookie";
        }

        public static int GetTodaySeedKey()
        {
            DateTime utc = DateTime.UtcNow;
            return utc.Year * 1000 + utc.DayOfYear;
        }

        public static int GetMultiBallCount(int streak)
        {
            if (streak >= 45) return 5;
            if (streak >= 30) return 4;
            if (streak >= 18) return 3;
            if (streak >= 8) return 2;
            return 1;
        }

        public static int GetNextStreakThreshold(int streak)
        {
            if (streak < 8) return 8;
            if (streak < 18) return 18;
            if (streak < 30) return 30;
            if (streak < 45) return 45;
            return 45;
        }

        public static int GetPrevStreakThreshold(int streak)
        {
            if (streak < 8) return 0;
            if (streak < 18) return 8;
            if (streak < 30) return 18;
            if (streak < 45) return 30;
            return 45;
        }

        public static DifficultySnapshot EvaluateDifficulty(float distance, float elapsedSeconds)
        {
            float d = Mathf.Max(0f, distance);
            float tNorm = Mathf.Clamp01(d / 1400f);
            float smooth = tNorm * tNorm * (3f - 2f * tNorm);

            float extraDist = Mathf.Max(0f, d - 1200f);
            float speed = Mathf.Lerp(11.0f, 28.5f, smooth) + 0.0045f * extraDist + Mathf.Min(3.0f, elapsedSeconds * 0.0065f);
            speed = Mathf.Min(36.0f, speed);

            float spacing = Mathf.Lerp(24.0f, 12.2f, Mathf.Clamp01(d / 1250f));
            spacing = Mathf.Max(10.0f, spacing - extraDist * 0.0014f);

            int zoneIndex = Mathf.FloorToInt(d / ZoneLengthMeters);
            int minHp;
            int maxHp;
            int prismReward;
            float gateSpeed;

            if (zoneIndex == 0)
            {
                minHp = 1;
                maxHp = 2;
                prismReward = 3;
                gateSpeed = 1.35f;
            }
            else if (zoneIndex == 1)
            {
                minHp = 2;
                maxHp = 4;
                prismReward = 3;
                gateSpeed = 1.80f;
            }
            else if (zoneIndex == 2)
            {
                minHp = 3;
                maxHp = 6;
                prismReward = 3;
                gateSpeed = 2.20f;
            }
            else if (zoneIndex == 3)
            {
                minHp = 5;
                maxHp = 10;
                prismReward = 3;
                gateSpeed = 2.65f;
            }
            else
            {
                int overdrive = zoneIndex - 4;
                minHp = 8 + overdrive * 3;
                maxHp = 16 + overdrive * 4;
                prismReward = 2;
                gateSpeed = 3.05f + overdrive * 0.35f;
            }

            float entropy = Mathf.Clamp01(d / 1350f);

            return new DifficultySnapshot
            {
                Speed = speed,
                WaveSpacing = spacing,
                MinBlockHp = minHp,
                MaxBlockHp = maxHp,
                PrismRewardBalls = prismReward,
                MovingGateSpeed = gateSpeed,
                ZoneIndex = zoneIndex,
                EntropyFactor = entropy
            };
        }

        public static readonly ZonePalette[] Palettes = new ZonePalette[]
        {
            new ZonePalette
            {
                NameTR = "BUZUL TÜNELİ",
                NameEN = "GLACIER TUNNEL",
                SkyFogColor = new Color(0.06f, 0.12f, 0.20f, 1f),
                TunnelWallColor = new Color(0.10f, 0.18f, 0.28f, 1f),
                TunnelRingColor = new Color(0.22f, 0.58f, 0.85f, 1f),
                AccentGlowColor = new Color(0.25f, 0.88f, 1.00f, 1f),
                GlassTint = new Color(0.55f, 0.90f, 1.00f, 0.44f),
                BlockLowHpColor = new Color(0.20f, 0.85f, 0.95f, 0.72f),
                BlockHighHpColor = new Color(0.95f, 0.35f, 0.32f, 0.82f)
            },
            new ZonePalette
            {
                NameTR = "KEHRİBAR TAPINAK",
                NameEN = "AMBER TEMPLE",
                SkyFogColor = new Color(0.18f, 0.11f, 0.06f, 1f),
                TunnelWallColor = new Color(0.24f, 0.15f, 0.09f, 1f),
                TunnelRingColor = new Color(0.92f, 0.58f, 0.18f, 1f),
                AccentGlowColor = new Color(1.00f, 0.78f, 0.25f, 1f),
                GlassTint = new Color(1.00f, 0.84f, 0.45f, 0.45f),
                BlockLowHpColor = new Color(0.95f, 0.78f, 0.25f, 0.72f),
                BlockHighHpColor = new Color(0.95f, 0.25f, 0.28f, 0.84f)
            },
            new ZonePalette
            {
                NameTR = "ZÜMRÜT MAHZEN",
                NameEN = "JADE VAULT",
                SkyFogColor = new Color(0.04f, 0.16f, 0.13f, 1f),
                TunnelWallColor = new Color(0.07f, 0.22f, 0.18f, 1f),
                TunnelRingColor = new Color(0.18f, 0.86f, 0.58f, 1f),
                AccentGlowColor = new Color(0.32f, 1.00f, 0.72f, 1f),
                GlassTint = new Color(0.45f, 1.00f, 0.78f, 0.44f),
                BlockLowHpColor = new Color(0.22f, 0.92f, 0.65f, 0.72f),
                BlockHighHpColor = new Color(1.00f, 0.32f, 0.45f, 0.84f)
            },
            new ZonePalette
            {
                NameTR = "NEON BOŞLUK",
                NameEN = "NEON ABYSS",
                SkyFogColor = new Color(0.10f, 0.05f, 0.20f, 1f),
                TunnelWallColor = new Color(0.14f, 0.08f, 0.26f, 1f),
                TunnelRingColor = new Color(0.75f, 0.28f, 0.96f, 1f),
                AccentGlowColor = new Color(0.92f, 0.42f, 1.00f, 1f),
                GlassTint = new Color(0.78f, 0.55f, 1.00f, 0.45f),
                BlockLowHpColor = new Color(0.42f, 0.86f, 1.00f, 0.74f),
                BlockHighHpColor = new Color(1.00f, 0.20f, 0.58f, 0.85f)
            },
            new ZonePalette
            {
                NameTR = "AŞIRI YÜK",
                NameEN = "CRIMSON OVERDRIVE",
                SkyFogColor = new Color(0.19f, 0.04f, 0.07f, 1f),
                TunnelWallColor = new Color(0.24f, 0.06f, 0.10f, 1f),
                TunnelRingColor = new Color(1.00f, 0.24f, 0.28f, 1f),
                AccentGlowColor = new Color(1.00f, 0.45f, 0.22f, 1f),
                GlassTint = new Color(1.00f, 0.52f, 0.45f, 0.46f),
                BlockLowHpColor = new Color(1.00f, 0.68f, 0.24f, 0.75f),
                BlockHighHpColor = new Color(1.00f, 0.12f, 0.22f, 0.88f)
            }
        };

        public static ZonePalette GetPaletteForZone(int zoneIndex)
        {
            if (zoneIndex < 0) zoneIndex = 0;
            if (zoneIndex >= Palettes.Length) return Palettes[Palettes.Length - 1];
            return Palettes[zoneIndex];
        }

        public static readonly UpgradeDefinition[] Upgrades = new UpgradeDefinition[]
        {
            new UpgradeDefinition
            {
                Id = UpgradeId.StartingBalls,
                NameTR = "Başlangıç Topları",
                NameEN = "Starting Ammo",
                DescTR = "Her oyuna +3 ekstra top ile başla",
                DescEN = "Start every run with +3 extra balls",
                MaxLevel = 5,
                BaseCost = 25,
                CostStep = 25
            },
            new UpgradeDefinition
            {
                Id = UpgradeId.CriticalChance,
                NameTR = "Kritik Vuruş",
                NameEN = "Critical Strike",
                DescTR = "Topların 2× hasar verme ihtimali (+%6/sv)",
                DescEN = "Chance for 2× critical ball damage (+6%/lv)",
                MaxLevel = 5,
                BaseCost = 30,
                CostStep = 30
            },
            new UpgradeDefinition
            {
                Id = UpgradeId.PrismLuck,
                NameTR = "Altın Prizma Şansı",
                NameEN = "Golden Prism Luck",
                DescTR = "+6 top ve +3 kristal veren altın prizmalar",
                DescEN = "Spawn rate of +6 ball Golden Prisms",
                MaxLevel = 5,
                BaseCost = 30,
                CostStep = 30
            },
            new UpgradeDefinition
            {
                Id = UpgradeId.PowerDuration,
                NameTR = "Güç & Fever Süresi",
                NameEN = "Power & Fever Time",
                DescTR = "Güçlendirmeleri ve Fever modunu uzatır",
                DescEN = "Extends power-ups and Surge Fever duration",
                MaxLevel = 5,
                BaseCost = 25,
                CostStep = 28
            },
            new UpgradeDefinition
            {
                Id = UpgradeId.CrashArmor,
                NameTR = "Çarpışma Zırhı",
                NameEN = "Impact Armor",
                DescTR = "Engele çarpınca kaybedilen topu azaltır (-1/sv)",
                DescEN = "Reduces ball penalty on obstacle crash (-1/lv)",
                MaxLevel = 5,
                BaseCost = 35,
                CostStep = 32
            }
        };

        public static UpgradeDefinition GetUpgradeDefinition(UpgradeId id)
        {
            for (int i = 0; i < Upgrades.Length; i++)
            {
                if (Upgrades[i].Id == id) return Upgrades[i];
            }
            return Upgrades[0];
        }

        public static readonly SkinDefinition[] Skins = new SkinDefinition[]
        {
            new SkinDefinition
            {
                Id = BallSkinId.ClassicSteel,
                NameTR = "Klasik Çelik",
                NameEN = "Classic Steel",
                ShardCost = 0,
                PrimaryColor = new Color(0.84f, 0.90f, 0.96f, 1f),
                EmissiveColor = new Color(0.28f, 0.65f, 0.92f, 1f),
                TrailColor = new Color(0.55f, 0.88f, 1.00f, 0.85f),
                IsAnimatedRainbow = false
            },
            new SkinDefinition
            {
                Id = BallSkinId.PlasmaCyan,
                NameTR = "Plazma Camgöbeği",
                NameEN = "Plasma Cyan",
                ShardCost = 40,
                PrimaryColor = new Color(0.20f, 0.95f, 1.00f, 1f),
                EmissiveColor = new Color(0.10f, 0.85f, 1.00f, 1f),
                TrailColor = new Color(0.20f, 1.00f, 0.95f, 0.90f),
                IsAnimatedRainbow = false
            },
            new SkinDefinition
            {
                Id = BallSkinId.SolarGold,
                NameTR = "Güneş Altını",
                NameEN = "Solar Gold",
                ShardCost = 90,
                PrimaryColor = new Color(1.00f, 0.82f, 0.25f, 1f),
                EmissiveColor = new Color(1.00f, 0.55f, 0.10f, 1f),
                TrailColor = new Color(1.00f, 0.78f, 0.22f, 0.90f),
                IsAnimatedRainbow = false
            },
            new SkinDefinition
            {
                Id = BallSkinId.EmeraldCore,
                NameTR = "Zümrüt Çekirdek",
                NameEN = "Emerald Core",
                ShardCost = 140,
                PrimaryColor = new Color(0.24f, 0.96f, 0.58f, 1f),
                EmissiveColor = new Color(0.10f, 0.85f, 0.42f, 1f),
                TrailColor = new Color(0.32f, 1.00f, 0.66f, 0.90f),
                IsAnimatedRainbow = false
            },
            new SkinDefinition
            {
                Id = BallSkinId.FrostDiamond,
                NameTR = "Buz Elması",
                NameEN = "Frost Diamond",
                ShardCost = 190,
                PrimaryColor = new Color(0.80f, 0.94f, 1.00f, 1f),
                EmissiveColor = new Color(0.45f, 0.82f, 1.00f, 1f),
                TrailColor = new Color(0.75f, 0.95f, 1.00f, 0.92f),
                IsAnimatedRainbow = false
            },
            new SkinDefinition
            {
                Id = BallSkinId.CrimsonNova,
                NameTR = "Kızıl Nova",
                NameEN = "Crimson Nova",
                ShardCost = 250,
                PrimaryColor = new Color(1.00f, 0.26f, 0.34f, 1f),
                EmissiveColor = new Color(1.00f, 0.18f, 0.12f, 1f),
                TrailColor = new Color(1.00f, 0.38f, 0.24f, 0.92f),
                IsAnimatedRainbow = false
            },
            new SkinDefinition
            {
                Id = BallSkinId.VoidPrism,
                NameTR = "Hiçlik Prizması",
                NameEN = "Void Prism",
                ShardCost = 320,
                PrimaryColor = new Color(0.85f, 0.30f, 1.00f, 1f),
                EmissiveColor = new Color(0.95f, 0.18f, 0.72f, 1f),
                TrailColor = new Color(0.92f, 0.35f, 1.00f, 0.92f),
                IsAnimatedRainbow = false
            },
            new SkinDefinition
            {
                Id = BallSkinId.ApexRainbow,
                NameTR = "Gökkuşağı Apex",
                NameEN = "Apex Rainbow",
                ShardCost = 450,
                PrimaryColor = new Color(1.00f, 0.45f, 0.85f, 1f),
                EmissiveColor = new Color(0.40f, 0.95f, 1.00f, 1f),
                TrailColor = new Color(1.00f, 0.85f, 0.30f, 0.95f),
                IsAnimatedRainbow = true
            }
        };

        public static SkinDefinition GetSkin(BallSkinId id)
        {
            for (int i = 0; i < Skins.Length; i++)
            {
                if (Skins[i].Id == id) return Skins[i];
            }
            return Skins[0];
        }

        public static readonly MissionDefinition[] Missions = new MissionDefinition[]
        {
            new MissionDefinition
            {
                Id = "m_shatter_25",
                DescTR = "25 kristal veya cam parçala",
                DescEN = "Shatter 25 crystals or glass",
                TargetCount = 25,
                RewardShards = 15,
                Type = MissionType.ShatterObjects
            },
            new MissionDefinition
            {
                Id = "m_dist_350",
                DescTR = "Tek oyunda 350m mesafeye ulaş",
                DescEN = "Reach 350m in a single run",
                TargetCount = 350,
                RewardShards = 18,
                Type = MissionType.ReachDistance
            },
            new MissionDefinition
            {
                Id = "m_blocks_12",
                DescTR = "12 numaralı blok kır",
                DescEN = "Break 12 numbered blocks",
                TargetCount = 12,
                RewardShards = 20,
                Type = MissionType.DestroyNumberedBlocks
            },
            new MissionDefinition
            {
                Id = "m_mult_4",
                DescTR = "x4 çoklu top serisine ulaş",
                DescEN = "Reach x4 multi-ball streak",
                TargetCount = 4,
                RewardShards = 25,
                Type = MissionType.ReachMultiplier
            },
            new MissionDefinition
            {
                Id = "m_boss_1",
                DescTR = "1 Bölge Koruyucusu (Boss) yen",
                DescEN = "Defeat 1 Zone Guardian Boss",
                TargetCount = 1,
                RewardShards = 30,
                Type = MissionType.DefeatBosses
            },
            new MissionDefinition
            {
                Id = "m_fever_2",
                DescTR = "2 kez Surge Fever başlat",
                DescEN = "Trigger Surge Fever 2 times",
                TargetCount = 2,
                RewardShards = 24,
                Type = MissionType.TriggerFever
            },
            new MissionDefinition
            {
                Id = "m_explode_4",
                DescTR = "4 patlayıcı küp patlat",
                DescEN = "Detonate 4 explosive cubes",
                TargetCount = 4,
                RewardShards = 22,
                Type = MissionType.TriggerExplosions
            },
            new MissionDefinition
            {
                Id = "m_shatter_60",
                DescTR = "60 obje parçala",
                DescEN = "Shatter 60 objects",
                TargetCount = 60,
                RewardShards = 28,
                Type = MissionType.ShatterObjects
            },
            new MissionDefinition
            {
                Id = "m_dist_600",
                DescTR = "Tek oyunda 600m mesafeye ulaş",
                DescEN = "Reach 600m in a single run",
                TargetCount = 600,
                RewardShards = 35,
                Type = MissionType.ReachDistance
            }
        };

        public static readonly AchievementDefinition[] Achievements = new AchievementDefinition[]
        {
            new AchievementDefinition
            {
                Id = AchievementId.FirstBoss,
                TitleTR = "İlk Zafer",
                TitleEN = "Guardian Slayer",
                DescTR = "İlk Bölge Koruyucusu Boss'u yen",
                DescEN = "Defeat your first Zone Boss",
                RewardShards = 30
            },
            new AchievementDefinition
            {
                Id = AchievementId.Reach1000m,
                TitleTR = "Derin Kaşif",
                TitleEN = "Kilometer Runner",
                DescTR = "Tek oyunda 1000m mesafeye ulaş",
                DescEN = "Reach 1000m in a single run",
                RewardShards = 50
            },
            new AchievementDefinition
            {
                Id = AchievementId.StreakX5,
                TitleTR = "Fırtına Yağmuru",
                TitleEN = "Fivefold Volley",
                DescTR = "x5 çoklu top seviyesine çık",
                DescEN = "Reach x5 multi-ball volley",
                RewardShards = 35
            },
            new AchievementDefinition
            {
                Id = AchievementId.ChainMaster,
                TitleTR = "Zincir Ustası",
                TitleEN = "Chain Reaction",
                DescTR = "Tek patlamayla 2+ blok kır",
                DescEN = "Break 2+ blocks in one explosion",
                RewardShards = 25
            },
            new AchievementDefinition
            {
                Id = AchievementId.FeverRush,
                TitleTR = "Aşırı Ateş",
                TitleEN = "Fever Overdrive",
                DescTR = "Toplam 5 kez Surge Fever aç",
                DescEN = "Trigger Surge Fever 5 times total",
                RewardShards = 40
            },
            new AchievementDefinition
            {
                Id = AchievementId.SkinCollector,
                TitleTR = "Koleksiyoncu",
                TitleEN = "Prism Collector",
                DescTR = "3 farklı top kostümü aç",
                DescEN = "Unlock 3 different ball skins",
                RewardShards = 45
            },
            new AchievementDefinition
            {
                Id = AchievementId.MaxUpgrade,
                TitleTR = "Mühendislik Zirvesi",
                TitleEN = "Apex Engineering",
                DescTR = "Bir geliştirmeyi Sv.5 (MAX) yap",
                DescEN = "Upgrade any stat to Lv.5 (MAX)",
                RewardShards = 60
            },
            new AchievementDefinition
            {
                Id = AchievementId.ReviveClutch,
                TitleTR = "Son Şans Kahramanı",
                TitleEN = "Clutch Comeback",
                DescTR = "Dirildikten sonra bir Boss yen",
                DescEN = "Defeat a Boss after reviving",
                RewardShards = 45
            }
        };

        public static AchievementDefinition GetAchievementDefinition(AchievementId id)
        {
            for (int i = 0; i < Achievements.Length; i++)
            {
                if (Achievements[i].Id == id) return Achievements[i];
            }
            return Achievements[0];
        }
    }
}
