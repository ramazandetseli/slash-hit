using System;
using UnityEngine;

namespace ShatterSurge
{
    public static class SaveSystem
    {
        private const string KeyBestScore = "SS_BestScore";
        private const string KeyBestDistance = "SS_BestDistance";
        private const string KeyTotalShatters = "SS_TotalShatters";
        private const string KeyPrismShards = "SS_PrismShards";
        private const string KeySelectedSkin = "SS_SelectedSkin";
        private const string KeyUnlockedSkins = "SS_UnlockedSkinsMask";
        private const string KeyLanguage = "SS_Language";
        private const string KeySound = "SS_SoundEnabled";
        private const string KeyMusic = "SS_MusicEnabled";
        private const string KeyHaptics = "SS_HapticsEnabled";

        // Profile & Settings
        private const string KeyPlayerName = "SS_PlayerName";
        private const string KeyAvatarIndex = "SS_AvatarIdx";
        private const string KeySfxVolume = "SS_SfxVol";
        private const string KeyMusicVolume = "SS_MusicVol";
        private const string KeyGraphicsQuality = "SS_GfxQuality";
        private const string KeyTargetFps = "SS_TargetFps";
        private const string KeyShakeScale = "SS_ShakeScale";
        private const string KeyAimAssist = "SS_AimAssist";

        // Career & PvP
        private const string KeyTotalRuns = "SS_TotalRuns";
        private const string KeyPvpElo = "SS_PvpElo";
        private const string KeyPvpWins = "SS_PvpWins";
        private const string KeyPvpLosses = "SS_PvpLosses";
        private const string KeyPvpWinStreak = "SS_PvpWinStreak";

        private const string KeyAccountXp = "SS_AccountXp";
        private const string KeyAccountLevel = "SS_AccountLevel";
        private const string KeyHighestZone = "SS_HighestZoneUnlocked";
        private const string KeySelectedStartZone = "SS_SelectedStartZone";
        private const string KeyUpgradePrefix = "SS_Upgrade_";

        private const string KeySlotMissionPrefix = "SS_SlotMission_";
        private const string KeySlotProgPrefix = "SS_SlotProg_";

        private const string KeyAchUnlockedMask = "SS_AchUnlocked";
        private const string KeyAchClaimedMask = "SS_AchClaimed";

        private const string KeyDailyStreakDay = "SS_DailyStreakDay";
        private const string KeyLastDailyClaimDayKey = "SS_LastDailyDayKey";
        private const string KeyDailyChallengeDayKey = "SS_DailyChallengeDayKey";
        private const string KeyDailyChallengeBest = "SS_DailyChallengeBest";

        private const string KeyTotalBosses = "SS_TotalBosses";
        private const string KeyTotalFevers = "SS_TotalFevers";
        private const string KeyTotalExplosions = "SS_TotalExplosions";

        public static readonly Color[] AvatarColors = new Color[]
        {
            new Color(0.22f, 0.85f, 1.00f, 1f),
            new Color(1.00f, 0.72f, 0.18f, 1f),
            new Color(0.24f, 0.96f, 0.58f, 1f),
            new Color(0.95f, 0.28f, 0.52f, 1f),
            new Color(0.75f, 0.38f, 1.00f, 1f),
            new Color(1.00f, 0.42f, 0.22f, 1f)
        };

        public static readonly string[] PresetCallsigns = new string[]
        {
            "Kıvılcım", "Fırtına", "BuzulAvcı", "Kristal", "NovaX", "PrizmaPro", "GölgeTop", "Şampiyon"
        };

        public static string PlayerName
        {
            get
            {
                string n = PlayerPrefs.GetString(KeyPlayerName, "");
                if (string.IsNullOrEmpty(n))
                {
                    n = "Oyuncu#" + UnityEngine.Random.Range(1000, 9999);
                    PlayerPrefs.SetString(KeyPlayerName, n);
                    PlayerPrefs.Save();
                }
                return n;
            }
            set
            {
                string clean = string.IsNullOrEmpty(value) ? "Oyuncu" : value.Trim();
                if (clean.Length > 14) clean = clean.Substring(0, 14);
                PlayerPrefs.SetString(KeyPlayerName, clean);
            }
        }

        public static int PlayerAvatarIndex
        {
            get { return Mathf.Clamp(PlayerPrefs.GetInt(KeyAvatarIndex, 0), 0, AvatarColors.Length - 1); }
            set { PlayerPrefs.SetInt(KeyAvatarIndex, Mathf.Clamp(value, 0, AvatarColors.Length - 1)); }
        }

        public static float SfxVolume
        {
            get { return Mathf.Clamp01(PlayerPrefs.GetFloat(KeySfxVolume, 0.9f)); }
            set { PlayerPrefs.SetFloat(KeySfxVolume, Mathf.Clamp01(value)); }
        }

        public static float MusicVolume
        {
            get { return Mathf.Clamp01(PlayerPrefs.GetFloat(KeyMusicVolume, 0.7f)); }
            set { PlayerPrefs.SetFloat(KeyMusicVolume, Mathf.Clamp01(value)); }
        }

        public static GraphicsQuality GraphicsQualityLevel
        {
            get { return (GraphicsQuality)Mathf.Clamp(PlayerPrefs.GetInt(KeyGraphicsQuality, (int)GraphicsQuality.High), 0, 2); }
            set { PlayerPrefs.SetInt(KeyGraphicsQuality, Mathf.Clamp((int)value, 0, 2)); }
        }

        public static int TargetFps
        {
            get
            {
                int fps = PlayerPrefs.GetInt(KeyTargetFps, 60);
                return (fps == 30 || fps == 60 || fps == 120) ? fps : 60;
            }
            set
            {
                int v = (value == 30 || value == 120) ? value : 60;
                PlayerPrefs.SetInt(KeyTargetFps, v);
            }
        }

        public static float ShakeScale
        {
            get { return Mathf.Clamp01(PlayerPrefs.GetFloat(KeyShakeScale, 1.0f)); }
            set { PlayerPrefs.SetFloat(KeyShakeScale, Mathf.Clamp01(value)); }
        }

        public static bool AimAssistEnabled
        {
            get { return PlayerPrefs.GetInt(KeyAimAssist, 1) == 1; }
            set { PlayerPrefs.SetInt(KeyAimAssist, value ? 1 : 0); }
        }

        public static int TotalRuns
        {
            get { return PlayerPrefs.GetInt(KeyTotalRuns, 0); }
            set { PlayerPrefs.SetInt(KeyTotalRuns, Mathf.Max(0, value)); }
        }

        public static int PvpElo
        {
            get { return Mathf.Max(100, PlayerPrefs.GetInt(KeyPvpElo, 1000)); }
            set { PlayerPrefs.SetInt(KeyPvpElo, Mathf.Max(100, value)); }
        }

        public static int PvpWins
        {
            get { return PlayerPrefs.GetInt(KeyPvpWins, 0); }
            set { PlayerPrefs.SetInt(KeyPvpWins, Mathf.Max(0, value)); }
        }

        public static int PvpLosses
        {
            get { return PlayerPrefs.GetInt(KeyPvpLosses, 0); }
            set { PlayerPrefs.SetInt(KeyPvpLosses, Mathf.Max(0, value)); }
        }

        public static int PvpWinStreak
        {
            get { return PlayerPrefs.GetInt(KeyPvpWinStreak, 0); }
            set { PlayerPrefs.SetInt(KeyPvpWinStreak, Mathf.Max(0, value)); }
        }

        public static int BestScore
        {
            get { return PlayerPrefs.GetInt(KeyBestScore, 0); }
            set { PlayerPrefs.SetInt(KeyBestScore, Mathf.Max(0, value)); }
        }

        public static float BestDistance
        {
            get { return PlayerPrefs.GetFloat(KeyBestDistance, 0f); }
            set { PlayerPrefs.SetFloat(KeyBestDistance, Mathf.Max(0f, value)); }
        }

        public static int TotalShatters
        {
            get { return PlayerPrefs.GetInt(KeyTotalShatters, 0); }
            set { PlayerPrefs.SetInt(KeyTotalShatters, Mathf.Max(0, value)); }
        }

        public static int PrismShards
        {
            get { return PlayerPrefs.GetInt(KeyPrismShards, 0); }
            set { PlayerPrefs.SetInt(KeyPrismShards, Mathf.Max(0, value)); }
        }

        public static BallSkinId SelectedSkin
        {
            get { return (BallSkinId)PlayerPrefs.GetInt(KeySelectedSkin, 0); }
            set { PlayerPrefs.SetInt(KeySelectedSkin, (int)value); }
        }

        public static int UnlockedSkinsMask
        {
            get { return PlayerPrefs.GetInt(KeyUnlockedSkins, 1); }
            set { PlayerPrefs.SetInt(KeyUnlockedSkins, value | 1); }
        }

        public static GameLanguage Language
        {
            get { return (GameLanguage)PlayerPrefs.GetInt(KeyLanguage, (int)GameLanguage.TR); }
            set { PlayerPrefs.SetInt(KeyLanguage, (int)value); }
        }

        public static bool SoundEnabled
        {
            get { return PlayerPrefs.GetInt(KeySound, 1) == 1; }
            set { PlayerPrefs.SetInt(KeySound, value ? 1 : 0); }
        }

        public static bool MusicEnabled
        {
            get { return PlayerPrefs.GetInt(KeyMusic, 1) == 1; }
            set { PlayerPrefs.SetInt(KeyMusic, value ? 1 : 0); }
        }

        public static bool HapticsEnabled
        {
            get { return PlayerPrefs.GetInt(KeyHaptics, 1) == 1; }
            set { PlayerPrefs.SetInt(KeyHaptics, value ? 1 : 0); }
        }

        public static int AccountXp
        {
            get { return PlayerPrefs.GetInt(KeyAccountXp, 0); }
            set { PlayerPrefs.SetInt(KeyAccountXp, Mathf.Max(0, value)); }
        }

        public static int AccountLevel
        {
            get { return PlayerPrefs.GetInt(KeyAccountLevel, 1); }
            set { PlayerPrefs.SetInt(KeyAccountLevel, Mathf.Max(1, value)); }
        }

        public static int HighestZoneUnlocked
        {
            get { return Mathf.Clamp(PlayerPrefs.GetInt(KeyHighestZone, 0), 0, 4); }
            set { PlayerPrefs.SetInt(KeyHighestZone, Mathf.Clamp(value, 0, 4)); }
        }

        public static int SelectedStartZone
        {
            get { return Mathf.Clamp(PlayerPrefs.GetInt(KeySelectedStartZone, 0), 0, HighestZoneUnlocked); }
            set { PlayerPrefs.SetInt(KeySelectedStartZone, Mathf.Clamp(value, 0, HighestZoneUnlocked)); }
        }

        public static int TotalBossesDefeated
        {
            get { return PlayerPrefs.GetInt(KeyTotalBosses, 0); }
            set { PlayerPrefs.SetInt(KeyTotalBosses, Mathf.Max(0, value)); }
        }

        public static int TotalFevers
        {
            get { return PlayerPrefs.GetInt(KeyTotalFevers, 0); }
            set { PlayerPrefs.SetInt(KeyTotalFevers, Mathf.Max(0, value)); }
        }

        public static int TotalExplosions
        {
            get { return PlayerPrefs.GetInt(KeyTotalExplosions, 0); }
            set { PlayerPrefs.SetInt(KeyTotalExplosions, Mathf.Max(0, value)); }
        }

        public static int ApplyDuelResult(bool won, int rivalElo, out int eloDelta)
        {
            int curElo = PvpElo;
            float expected = 1f / (1f + Mathf.Pow(10f, (rivalElo - curElo) / 400f));
            float actual = won ? 1f : 0f;
            eloDelta = Mathf.RoundToInt(32f * (actual - expected));
            if (won && eloDelta < 12) eloDelta = 12;
            if (!won && eloDelta > -8) eloDelta = -8;

            int nextElo = Mathf.Max(100, curElo + eloDelta);
            PvpElo = nextElo;
            if (won)
            {
                PvpWins++;
                PvpWinStreak++;
            }
            else
            {
                PvpLosses++;
                PvpWinStreak = 0;
            }
            Save();
            return nextElo;
        }

        public static void AddAccountXp(int xp, out bool leveledUp, out int bonusShards)
        {
            leveledUp = false;
            bonusShards = 0;
            if (xp <= 0) return;

            int curXp = AccountXp + xp;
            int curLv = AccountLevel;

            while (curXp >= GameConfig.GetXpRequiredForLevel(curLv))
            {
                curXp -= GameConfig.GetXpRequiredForLevel(curLv);
                curLv++;
                leveledUp = true;
                bonusShards += 25;
            }

            AccountXp = curXp;
            AccountLevel = curLv;
            if (bonusShards > 0)
            {
                PrismShards += bonusShards;
            }
            Save();
        }

        public static int GetUpgradeLevel(UpgradeId id)
        {
            return Mathf.Clamp(PlayerPrefs.GetInt(KeyUpgradePrefix + (int)id, 0), 0, 5);
        }

        public static bool TryPurchaseUpgrade(UpgradeId id)
        {
            UpgradeDefinition def = GameConfig.GetUpgradeDefinition(id);
            int curLv = GetUpgradeLevel(id);
            if (curLv >= def.MaxLevel) return false;

            int cost = GameConfig.GetUpgradeCost(id, curLv);
            if (PrismShards < cost) return false;

            PrismShards -= cost;
            int nextLv = curLv + 1;
            PlayerPrefs.SetInt(KeyUpgradePrefix + (int)id, nextLv);
            if (nextLv >= def.MaxLevel)
            {
                UnlockAchievement(AchievementId.MaxUpgrade);
            }
            Save();
            return true;
        }

        public static bool IsSkinUnlocked(BallSkinId skin)
        {
            int bit = 1 << (int)skin;
            return (UnlockedSkinsMask & bit) != 0;
        }

        public static int GetUnlockedSkinCount()
        {
            int mask = UnlockedSkinsMask;
            int count = 0;
            for (int i = 0; i < GameConfig.Skins.Length; i++)
            {
                if ((mask & (1 << i)) != 0) count++;
            }
            return count;
        }

        public static bool TryUnlockSkin(SkinDefinition skin)
        {
            if (IsSkinUnlocked(skin.Id))
            {
                SelectedSkin = skin.Id;
                Save();
                return true;
            }
            if (PrismShards < skin.ShardCost) return false;

            PrismShards -= skin.ShardCost;
            UnlockedSkinsMask = UnlockedSkinsMask | (1 << (int)skin.Id);
            SelectedSkin = skin.Id;
            if (GetUnlockedSkinCount() >= 3)
            {
                UnlockAchievement(AchievementId.SkinCollector);
            }
            Save();
            return true;
        }

        public static ActiveMissionSlot GetMissionSlot(int slot)
        {
            int s = Mathf.Clamp(slot, 0, GameConfig.MissionSlotCount - 1);
            int defaultMission = s % GameConfig.Missions.Length;
            int mIdx = PlayerPrefs.GetInt(KeySlotMissionPrefix + s, defaultMission) % GameConfig.Missions.Length;
            int prog = PlayerPrefs.GetInt(KeySlotProgPrefix + s, 0);
            return new ActiveMissionSlot
            {
                SlotIndex = s,
                MissionIndex = mIdx,
                Progress = prog
            };
        }

        public static int AdvanceAllMissionSlots(MissionType type, int amount, bool isPeakValue, out int completedCount)
        {
            int totalRewards = 0;
            completedCount = 0;

            for (int s = 0; s < GameConfig.MissionSlotCount; s++)
            {
                ActiveMissionSlot slot = GetMissionSlot(s);
                MissionDefinition def = GameConfig.Missions[slot.MissionIndex];
                if (def.Type != type) continue;

                int nextProg = isPeakValue ? Mathf.Max(slot.Progress, amount) : slot.Progress + amount;
                if (nextProg >= def.TargetCount)
                {
                    totalRewards += def.RewardShards;
                    PrismShards += def.RewardShards;
                    completedCount++;

                    int nextMissionIdx = (slot.MissionIndex + GameConfig.MissionSlotCount) % GameConfig.Missions.Length;
                    PlayerPrefs.SetInt(KeySlotMissionPrefix + s, nextMissionIdx);
                    PlayerPrefs.SetInt(KeySlotProgPrefix + s, 0);
                }
                else
                {
                    PlayerPrefs.SetInt(KeySlotProgPrefix + s, nextProg);
                }
            }

            if (completedCount > 0) Save();
            return totalRewards;
        }

        public static bool IsAchievementUnlocked(AchievementId id)
        {
            int mask = PlayerPrefs.GetInt(KeyAchUnlockedMask, 0);
            return (mask & (1 << (int)id)) != 0;
        }

        public static bool IsAchievementClaimed(AchievementId id)
        {
            int mask = PlayerPrefs.GetInt(KeyAchClaimedMask, 0);
            return (mask & (1 << (int)id)) != 0;
        }

        public static bool UnlockAchievement(AchievementId id)
        {
            if (IsAchievementUnlocked(id)) return false;
            int mask = PlayerPrefs.GetInt(KeyAchUnlockedMask, 0);
            PlayerPrefs.SetInt(KeyAchUnlockedMask, mask | (1 << (int)id));
            Save();
            return true;
        }

        public static int ClaimAchievement(AchievementId id)
        {
            if (!IsAchievementUnlocked(id) || IsAchievementClaimed(id)) return 0;
            int mask = PlayerPrefs.GetInt(KeyAchClaimedMask, 0);
            PlayerPrefs.SetInt(KeyAchClaimedMask, mask | (1 << (int)id));
            AchievementDefinition def = GameConfig.GetAchievementDefinition(id);
            PrismShards += def.RewardShards;
            Save();
            return def.RewardShards;
        }

        public static int GetUnclaimedAchievementCount()
        {
            int unlocked = PlayerPrefs.GetInt(KeyAchUnlockedMask, 0);
            int claimed = PlayerPrefs.GetInt(KeyAchClaimedMask, 0);
            int unclaimed = unlocked & (~claimed);
            int count = 0;
            for (int i = 0; i < GameConfig.Achievements.Length; i++)
            {
                if ((unclaimed & (1 << i)) != 0) count++;
            }
            return count;
        }

        public static int DailyStreakDay
        {
            get { return Mathf.Clamp(PlayerPrefs.GetInt(KeyDailyStreakDay, 0), 0, 6); }
            private set { PlayerPrefs.SetInt(KeyDailyStreakDay, Mathf.Clamp(value, 0, 6)); }
        }

        public static bool CanClaimDailyReward()
        {
            int today = GameConfig.GetTodaySeedKey();
            int lastClaimed = PlayerPrefs.GetInt(KeyLastDailyClaimDayKey, -1);
            return lastClaimed != today;
        }

        public static bool ClaimDailyReward(out int shardsAwarded, out int claimedDayIndex)
        {
            shardsAwarded = 0;
            claimedDayIndex = DailyStreakDay;
            if (!CanClaimDailyReward()) return false;

            int today = GameConfig.GetTodaySeedKey();
            int lastClaimed = PlayerPrefs.GetInt(KeyLastDailyClaimDayKey, -1);

            if (lastClaimed > 0 && today - lastClaimed > 2 && today / 1000 == lastClaimed / 1000)
            {
                DailyStreakDay = 0;
                claimedDayIndex = 0;
            }

            shardsAwarded = GameConfig.DailyLoginRewards[claimedDayIndex];
            PrismShards += shardsAwarded;
            PlayerPrefs.SetInt(KeyLastDailyClaimDayKey, today);
            DailyStreakDay = (claimedDayIndex + 1) % 7;
            Save();
            return true;
        }

        public static int GetTodayDailyBest()
        {
            int today = GameConfig.GetTodaySeedKey();
            int storedDay = PlayerPrefs.GetInt(KeyDailyChallengeDayKey, -1);
            if (storedDay != today) return 0;
            return PlayerPrefs.GetInt(KeyDailyChallengeBest, 0);
        }

        public static bool UpdateTodayDailyBest(int score)
        {
            int today = GameConfig.GetTodaySeedKey();
            int curBest = GetTodayDailyBest();
            if (score > curBest)
            {
                PlayerPrefs.SetInt(KeyDailyChallengeDayKey, today);
                PlayerPrefs.SetInt(KeyDailyChallengeBest, score);
                Save();
                return true;
            }
            return false;
        }

        public static void ResetAllProgress()
        {
            GameLanguage savedLang = Language;
            PlayerPrefs.DeleteAll();
            Language = savedLang;
            Save();
        }

        public static void Save()
        {
            PlayerPrefs.Save();
        }
    }
}
