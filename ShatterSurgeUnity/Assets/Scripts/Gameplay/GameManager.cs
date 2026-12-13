using System.Collections.Generic;
using UnityEngine;

namespace ShatterSurge
{
    public class GameManager : MonoBehaviour
    {
        public GamePhase Phase { get; private set; }
        public GameMode CurrentMode { get; private set; }
        public int CurrentBalls { get; private set; }
        public int Score { get; private set; }
        public int Streak { get; private set; }
        public int TotalShatters { get; private set; }
        public int ShardsEarnedThisRun { get; private set; }
        public int RevivesUsed { get; private set; }
        public int BossesDefeatedThisRun { get; private set; }
        public float DistanceMeters { get; private set; }
        public float ElapsedRunTime { get; private set; }
        public float ShieldTimer { get; private set; }
        public PowerUpKind ActivePowerUp { get; private set; }
        public float PowerUpTimer { get; private set; }

        public float FeverCharge { get; private set; }
        public bool IsFeverActive { get; private set; }
        public float FeverTimer { get; private set; }

        private CorridorGenerator _corridor;
        private CameraRig _cameraRig;
        private InputHandler _input;
        private ProceduralAudio _audio;
        private AdManager _adManager;
        private UIManager _ui;
        private BossController _boss;
        private LeaderboardService _leaderboard;
        private MultiplayerManager _multiplayer;

        private ComponentPool<ProjectileBall> _ballPool;
        private readonly List<ProjectileBall> _activeBalls = new List<ProjectileBall>();
        private Transform _projectileRoot;

        private float _menuGlideTime;
        private float _reviveCountdown;
        private int _lastReviveWholeSec;
        private int _lastZoneIndex;
        private int _nextBossZoneIndex;
        private bool _pendingSabotageOut;
        private string _pendingDeathReason = "reason_ammo";
        private bool _doubleShardsClaimed;
        private RunSummary _lastRunSummary;
        private bool _initialized;

        public void Initialize(
            CorridorGenerator corridor,
            CameraRig cameraRig,
            InputHandler input,
            ProceduralAudio audio,
            AdManager adManager,
            UIManager ui,
            BossController boss,
            LeaderboardService leaderboard,
            MultiplayerManager multiplayer)
        {
            if (_initialized) return;
            _initialized = true;

            _corridor = corridor;
            _cameraRig = cameraRig;
            _input = input;
            _audio = audio;
            _adManager = adManager;
            _ui = ui;
            _boss = boss;
            _leaderboard = leaderboard;
            _multiplayer = multiplayer;

            ApplyDeviceSettings();
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            _projectileRoot = new GameObject("ProjectileRoot").transform;
            _projectileRoot.SetParent(transform, false);
            _ballPool = new ComponentPool<ProjectileBall>(() =>
            {
                GameObject go = new GameObject("Ball");
                ProjectileBall b = go.AddComponent<ProjectileBall>();
                b.EnsureVisuals();
                return b;
            }, _projectileRoot, 36);

            EnterMainMenu();
        }

        public void ApplyDeviceSettings()
        {
            Application.targetFrameRate = SaveSystem.TargetFps;
            if (_audio != null) _audio.RefreshMusicState();
        }

        public void EnterMainMenu()
        {
            ClearActiveBalls();
            _boss.ResetBoss();
            if (_multiplayer != null) _multiplayer.EndMatch();
            _corridor.ResetCorridor(0f, -1, SaveSystem.SelectedStartZone);
            _corridor.SetRivalGhost(false, 0f, 0f, Color.white);
            _cameraRig.ResetToStart();
            Phase = GamePhase.MainMenu;
            _menuGlideTime = 0f;
            _ui.SetPhase(GamePhase.MainMenu);
            _ui.RefreshMenuStats();
        }

        public void StartNewRun(GameMode mode = GameMode.Classic, int startZoneIndex = -1)
        {
            if (mode == GameMode.MultiplayerDuel)
            {
                StartQuickDuel();
                return;
            }
            if (_multiplayer != null) _multiplayer.EndMatch();
            BeginRunInternal(mode, startZoneIndex, -1);
        }

        public void StartQuickDuel()
        {
            _multiplayer.StartQuickMatch();
            BeginRunInternal(GameMode.MultiplayerDuel, 0, _multiplayer.MatchSeed);
        }

        public void StartLanDuel(bool isHost, string remoteIp, int listenPort, int remotePort)
        {
            _multiplayer.StartLanMatch(isHost, remoteIp, listenPort, remotePort);
            BeginRunInternal(GameMode.MultiplayerDuel, 0, _multiplayer.MatchSeed);
        }

        private void BeginRunInternal(GameMode mode, int startZoneIndex, int forcedSeed)
        {
            _audio.PlayUiClick();
            ClearActiveBalls();
            _boss.ResetBoss();

            CurrentMode = mode;
            SaveSystem.TotalRuns++;

            int zoneStart = (mode == GameMode.DailyChallenge || mode == GameMode.MultiplayerDuel)
                ? 0
                : (startZoneIndex >= 0 ? Mathf.Clamp(startZoneIndex, 0, SaveSystem.HighestZoneUnlocked) : SaveSystem.SelectedStartZone);

            float startZ = zoneStart * GameConfig.ZoneLengthMeters;
            int seed = forcedSeed >= 0
                ? forcedSeed
                : (mode == GameMode.DailyChallenge ? GameConfig.GetTodaySeedKey() : -1);
            float goldenChance = GameConfig.GetGoldenPrismChance(SaveSystem.GetUpgradeLevel(UpgradeId.PrismLuck));

            _corridor.ResetCorridor(startZ, seed, zoneStart, goldenChance);
            _corridor.SetRivalGhost(false, 0f, 0f, Color.white);
            _cameraRig.ResetToStart();
            if (startZ > 0f)
            {
                _cameraRig.SetStartZ(startZ);
            }

            CurrentBalls = GameConfig.GetStartingBalls(SaveSystem.GetUpgradeLevel(UpgradeId.StartingBalls));
            Score = 0;
            Streak = 0;
            TotalShatters = 0;
            ShardsEarnedThisRun = 0;
            RevivesUsed = 0;
            BossesDefeatedThisRun = 0;
            DistanceMeters = startZ;
            ElapsedRunTime = 0f;
            ShieldTimer = 1.4f;
            ActivePowerUp = PowerUpKind.None;
            PowerUpTimer = 0f;
            FeverCharge = 0f;
            IsFeverActive = false;
            FeverTimer = 0f;
            _pendingSabotageOut = false;
            _lastZoneIndex = zoneStart;
            _nextBossZoneIndex = zoneStart;
            _doubleShardsClaimed = false;
            _pendingDeathReason = "reason_ammo";

            Phase = GamePhase.Playing;
            _ui.SetPhase(GamePhase.Playing);
            RefreshHud();
            _ui.ShowFloatingMessage(Localization.Get("tap_hint"), new Color(0.55f, 0.92f, 1f, 1f));
        }

        public void TogglePause()
        {
            _audio.PlayUiClick();
            if (Phase == GamePhase.Playing)
            {
                Phase = GamePhase.Paused;
                _ui.SetPhase(GamePhase.Paused);
            }
            else if (Phase == GamePhase.Paused)
            {
                Phase = GamePhase.Playing;
                _ui.SetPhase(GamePhase.Playing);
            }
        }

        public void RequestReviveByAd()
        {
            if (Phase != GamePhase.ReviveOffer) return;
            _audio.PlayUiClick();

            if (!_adManager.IsRewardedAdReady())
            {
                DeclineRevive();
                return;
            }

            Phase = GamePhase.WatchingAd;
            _ui.SetPhase(GamePhase.WatchingAd);
            _adManager.ShowRewardedAd("revive_continue", OnReviveAdRewarded, OnReviveAdFailed);
        }

        public void DeclineRevive()
        {
            if (Phase != GamePhase.ReviveOffer && Phase != GamePhase.WatchingAd) return;
            _audio.PlayUiClick();
            FinalizeGameOver();
        }

        public void RequestFreeShardsAd()
        {
            if (Phase != GamePhase.MainMenu || !_adManager.IsRewardedAdReady()) return;
            _audio.PlayUiClick();
            Phase = GamePhase.WatchingAd;
            _ui.SetPhase(GamePhase.WatchingAd);

            _adManager.ShowRewardedAd("free_shards", () =>
            {
                SaveSystem.PrismShards += GameConfig.FreeAdShardsReward;
                SaveSystem.Save();
                _audio.PlayPowerUp();
                Phase = GamePhase.MainMenu;
                _ui.SetPhase(GamePhase.MainMenu);
                _ui.RefreshMenuStats();
            }, () =>
            {
                Phase = GamePhase.MainMenu;
                _ui.SetPhase(GamePhase.MainMenu);
            });
        }

        public void RequestDoubleShardsAd()
        {
            if (Phase != GamePhase.GameOver || _doubleShardsClaimed || ShardsEarnedThisRun <= 0) return;
            _audio.PlayUiClick();
            if (!_adManager.IsRewardedAdReady()) return;

            Phase = GamePhase.WatchingAd;
            _ui.SetPhase(GamePhase.WatchingAd);

            _adManager.ShowRewardedAd("double_shards", () =>
            {
                _doubleShardsClaimed = true;
                int bonus = ShardsEarnedThisRun;
                ShardsEarnedThisRun += bonus;
                SaveSystem.PrismShards += bonus;
                SaveSystem.Save();
                _audio.PlayPowerUp();

                _lastRunSummary.ShardsEarned = ShardsEarnedThisRun;
                Phase = GamePhase.GameOver;
                _ui.SetPhase(GamePhase.GameOver);
                _ui.PopulateGameOver(_lastRunSummary, false);
            }, () =>
            {
                Phase = GamePhase.GameOver;
                _ui.SetPhase(GamePhase.GameOver);
            });
        }

        private void OnReviveAdRewarded()
        {
            RevivesUsed++;
            CurrentBalls += GameConfig.ReviveRewardBalls;
            ShieldTimer = GameConfig.ReviveShieldDuration;
            ActivePowerUp = PowerUpKind.SlowMo;
            PowerUpTimer = GameConfig.ReviveSlowMoDuration;

            _corridor.ClearAheadForRevive(_cameraRig.ForwardZ, 34f);
            _audio.PlayPowerUp();

            Phase = GamePhase.Playing;
            _ui.SetPhase(GamePhase.Playing);
            RefreshHud();
            _ui.ShowFloatingMessage("+" + GameConfig.ReviveRewardBalls + " " + Localization.Get("balls") + "!", new Color(0.25f, 1f, 0.6f, 1f));
        }

        private void OnReviveAdFailed()
        {
            FinalizeGameOver();
        }

        private void Update()
        {
            if (!_initialized) return;

            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            _audio.UpdateMusicMood(Phase, IsFeverActive, _boss.IsActive, dt);

            if (Phase == GamePhase.MainMenu)
            {
                _menuGlideTime += dt;
                DifficultySnapshot menuDiff = GameConfig.EvaluateDifficulty(SaveSystem.SelectedStartZone * GameConfig.ZoneLengthMeters, 0f);
                _cameraRig.Step(7.5f, dt, _menuGlideTime, false, false);
                _corridor.Step(_cameraRig.ForwardZ, _menuGlideTime, dt, menuDiff, false, false);
                return;
            }

            if (Phase == GamePhase.ReviveOffer)
            {
                _reviveCountdown -= Time.unscaledDeltaTime;
                int whole = Mathf.CeilToInt(Mathf.Max(0f, _reviveCountdown));
                if (whole != _lastReviveWholeSec && whole > 0)
                {
                    _lastReviveWholeSec = whole;
                    _audio.PlayTick(1f);
                }
                _ui.UpdateReviveCountdown(Mathf.Max(0f, _reviveCountdown), GameConfig.ReviveOfferDuration);
                if (_reviveCountdown <= 0f)
                {
                    FinalizeGameOver();
                }
                return;
            }

            if (Phase != GamePhase.Playing)
            {
                return;
            }

            StepGameplay(dt);
        }

        private void StepGameplay(float dt)
        {
            if (ShieldTimer > 0f) ShieldTimer = Mathf.Max(0f, ShieldTimer - dt);
            if (PowerUpTimer > 0f)
            {
                PowerUpTimer = Mathf.Max(0f, PowerUpTimer - dt);
                if (PowerUpTimer <= 0f) ActivePowerUp = PowerUpKind.None;
            }
            if (IsFeverActive)
            {
                FeverTimer = Mathf.Max(0f, FeverTimer - dt);
                FeverCharge = Mathf.Clamp01(FeverTimer / GameConfig.GetFeverDuration(SaveSystem.GetUpgradeLevel(UpgradeId.PowerDuration))) * 100f;
                if (FeverTimer <= 0f)
                {
                    IsFeverActive = false;
                    FeverCharge = 0f;
                }
            }

            bool isSlowMo = ActivePowerUp == PowerUpKind.SlowMo;
            float simDt = isSlowMo ? dt * GameConfig.ReviveSlowMoScale : dt;

            ElapsedRunTime += simDt;
            DifficultySnapshot diff = GameConfig.EvaluateDifficulty(DistanceMeters, ElapsedRunTime);

            float prevZ = _cameraRig.ForwardZ;
            _cameraRig.Step(diff.Speed, simDt, ElapsedRunTime, isSlowMo, true);
            DistanceMeters = _cameraRig.ForwardZ;

            if (DistanceMeters >= 1000f)
            {
                TryUnlockAchievement(AchievementId.Reach1000m);
            }

            if (diff.ZoneIndex > _lastZoneIndex)
            {
                _lastZoneIndex = diff.ZoneIndex;
                _audio.PlayPowerUp();
                string zoneTitle = Localization.Get("zone") + " " + (diff.ZoneIndex + 1) + ": " + Localization.GetZoneName(diff.ZoneIndex);
                _ui.ShowFloatingMessage(zoneTitle, GameConfig.GetPaletteForZone(diff.ZoneIndex).AccentGlowColor);
            }

            float nextBossTriggerZ = (_nextBossZoneIndex + 1) * GameConfig.ZoneLengthMeters - 25f;
            if (!_boss.IsActive && DistanceMeters >= nextBossTriggerZ)
            {
                _boss.StartBossEncounter(_nextBossZoneIndex, _cameraRig.ForwardZ);
                _nextBossZoneIndex++;
            }

            int distBonus = Mathf.FloorToInt(DistanceMeters) - Mathf.FloorToInt(prevZ);
            if (distBonus > 0)
            {
                Score += distBonus * (IsFeverActive ? 2 : 1);
                CheckMission(MissionType.ReachDistance, Mathf.FloorToInt(DistanceMeters), true);
            }

            _corridor.Step(_cameraRig.ForwardZ, ElapsedRunTime, simDt, diff, true, _boss.IsActive);
            _boss.Step(_cameraRig.ForwardZ, simDt, ElapsedRunTime, HandleBossDefeated);

            float cooldown = IsFeverActive ? GameConfig.FeverFireCooldownSeconds : GameConfig.FireCooldownSeconds;
            bool canShoot = IsFeverActive || CurrentBalls > 0;
            if (canShoot && _input.PollShootRay(dt, cooldown, out Ray aimRay, out Vector2 normScreenPos))
            {
                FireBalls(aimRay, normScreenPos.x * 2f - 1f, diff.Speed);
                _ui.ShowTapReticle(normScreenPos);
            }

            for (int i = _activeBalls.Count - 1; i >= 0; i--)
            {
                if (!_activeBalls[i].Step(simDt, _cameraRig.ForwardZ, _corridor.ActiveObstacles))
                {
                    _activeBalls.RemoveAt(i);
                }
            }

            CheckPlayerCollisions();

            // Multiplayer 1v1 Duel live sync & sabotage
            if (CurrentMode == GameMode.MultiplayerDuel && Phase == GamePhase.Playing)
            {
                DuelSnapshot snap = new DuelSnapshot
                {
                    Score = Score,
                    Distance = DistanceMeters,
                    Balls = CurrentBalls,
                    IsAlive = CurrentBalls > 0 || _activeBalls.Count > 0 || IsFeverActive
                };
                bool sentSabotage = _multiplayer.StepMatch(
                    dt,
                    snap,
                    _pendingSabotageOut,
                    out bool receivedSabotage,
                    out bool matchEnded,
                    out bool localWon
                );
                _pendingSabotageOut = false;

                if (sentSabotage)
                {
                    _ui.ShowFloatingMessage(Localization.Get("mp_sabotage_sent"), new Color(0.35f, 1f, 0.72f, 1f));
                }
                if (receivedSabotage)
                {
                    _audio.PlaySabotage();
                    int sabHp = Mathf.Clamp(3 + diff.ZoneIndex * 2, 3, 9);
                    _corridor.SpawnSabotageBlock(_cameraRig.ForwardZ, sabHp);
                    _ui.ShowFloatingMessage(Localization.Get("mp_sabotage_in"), new Color(1f, 0.25f, 0.45f, 1f));
                }

                RivalProfile rival = _multiplayer.Rival;
                Color rivalCol = SaveSystem.AvatarColors[Mathf.Clamp(rival.AvatarIndex, 0, SaveSystem.AvatarColors.Length - 1)];
                _corridor.SetRivalGhost(true, _multiplayer.LatestRival.Distance, _cameraRig.ForwardZ, rivalCol);

                if (matchEnded)
                {
                    FinishDuelMatch(localWon);
                    return;
                }
            }

            if (!IsFeverActive && CurrentBalls <= 0 && _activeBalls.Count == 0 && Phase == GamePhase.Playing)
            {
                _pendingDeathReason = "reason_ammo";
                TriggerOutOfBallsOrCrashLoss();
                return;
            }

            RefreshHud();
        }

        private void FireBalls(Ray aimRay, float normSignedX, float forwardSpeed)
        {
            if (!IsFeverActive)
            {
                CurrentBalls = Mathf.Max(0, CurrentBalls - 1);
            }

            int multiCount = GameConfig.GetMultiBallCount(Streak);
            _audio.PlayThrow(multiCount);
            _cameraRig.NudgeAimSway(normSignedX);

            Vector3 targetPoint = aimRay.GetPoint(28f);
            if (SaveSystem.AimAssistEnabled)
            {
                targetPoint = ApplyAimAssist(aimRay, targetPoint);
            }

            Vector3 spawnOrigin = _cameraRig.EyePosition + new Vector3(0f, -0.45f, 0.9f);
            Vector3 baseDir = (targetPoint - spawnOrigin).normalized;
            float launchSpeed = 54f + forwardSpeed * 0.6f;

            SkinDefinition skin = GameConfig.GetSkin(SaveSystem.SelectedSkin);
            bool piercing = ActivePowerUp == PowerUpKind.Piercing;
            bool megaBall = ActivePowerUp == PowerUpKind.MegaBall;
            bool splitShot = ActivePowerUp == PowerUpKind.SplitShot;

            float critChance = GameConfig.GetCritChance(SaveSystem.GetUpgradeLevel(UpgradeId.CriticalChance));
            bool isCrit = Random.value < critChance;

            for (int i = 0; i < multiCount; i++)
            {
                float offsetIdx = i - (multiCount - 1) * 0.5f;
                Vector3 spreadOffset = new Vector3(offsetIdx * 0.032f, Mathf.Abs(offsetIdx) * 0.008f, 0f);
                Vector3 dir = (baseDir + spreadOffset).normalized;
                Vector3 vel = dir * launchSpeed;

                ProjectileBall ball = _ballPool.Get();
                ball.Launch(
                    spawnOrigin + new Vector3(offsetIdx * 0.16f, 0f, 0f),
                    vel,
                    skin,
                    piercing,
                    megaBall,
                    isCrit,
                    splitShot,
                    IsFeverActive,
                    false,
                    HandleBallHitObstacle,
                    ReleaseBall
                );
                _activeBalls.Add(ball);
            }
        }

        private void SpawnSplitChildren(Vector3 hitPoint, Vector3 baseVel)
        {
            SkinDefinition skin = GameConfig.GetSkin(SaveSystem.SelectedSkin);
            float speed = Mathf.Max(34f, baseVel.magnitude * 0.85f);
            Vector3 forward = baseVel.normalized;
            Vector3[] offsets = new Vector3[] { new Vector3(-0.34f, 0.12f, 0f), new Vector3(0.34f, 0.12f, 0f) };

            for (int i = 0; i < offsets.Length; i++)
            {
                Vector3 dir = (forward + offsets[i]).normalized;
                ProjectileBall child = _ballPool.Get();
                child.Launch(
                    hitPoint - forward * 0.2f,
                    dir * speed,
                    skin,
                    false,
                    false,
                    false,
                    false,
                    IsFeverActive,
                    true,
                    HandleBallHitObstacle,
                    ReleaseBall
                );
                _activeBalls.Add(child);
            }
        }

        private Vector3 ApplyAimAssist(Ray ray, Vector3 fallbackPoint)
        {
            ObstacleEntity best = null;
            float bestScore = float.MaxValue;
            List<ObstacleEntity> list = _corridor.ActiveObstacles;

            for (int i = 0; i < list.Count; i++)
            {
                ObstacleEntity obs = list[i];
                if (obs == null || obs.IsBroken || obs.Kind == ObstacleKind.ObsidianPillar) continue;

                Vector3 toObs = obs.transform.position - ray.origin;
                float zDist = toObs.z;
                if (zDist < 3f || zDist > 42f) continue;

                float distToRay = Vector3.Cross(ray.direction, toObs).magnitude;
                float assistRadius = (obs.Kind == ObstacleKind.CrystalPrism || obs.Kind == ObstacleKind.GoldenPrism || obs.Kind == ObstacleKind.PowerUpOrb || obs.Kind == ObstacleKind.BossCore) ? 1.2f : 0.95f;
                if (distToRay < assistRadius && distToRay < bestScore)
                {
                    bestScore = distToRay;
                    best = obs;
                }
            }

            if (best != null)
            {
                return Vector3.Lerp(fallbackPoint, best.transform.position, 0.74f);
            }
            return fallbackPoint;
        }

        private void HandleBallHitObstacle(ProjectileBall ball, ObstacleEntity obs, Vector3 hitPoint, Vector3 hitNormal)
        {
            if (obs == null || obs.IsBroken) return;

            if (ball.CanTriggerSplit && obs.Kind != ObstacleKind.CrystalPrism && obs.Kind != ObstacleKind.GoldenPrism)
            {
                ball.MarkSplitUsed();
                SpawnSplitChildren(hitPoint, ball.CurrentVelocity);
            }

            if (obs.Kind == ObstacleKind.ObsidianPillar)
            {
                _audio.PlayBlockHit(12);
                _corridor.SpawnShardBurst(hitPoint, new Color(1f, 0.45f, 0.25f, 1f), 4, 4.5f);
                return;
            }

            bool damaged = obs.TakeDamage(ball.Damage, ball.IsPiercing, out bool shattered);
            if (!damaged) return;

            if (ball.IsCritical)
            {
                _audio.PlayCrit();
                _corridor.SpawnShockwave(hitPoint, new Color(1f, 0.85f, 0.22f, 1f), 0.2f, 1.4f, 0.28f);
                _ui.ShowFloatingMessage(Localization.Get("crit_hit"), new Color(1f, 0.86f, 0.25f, 1f));
            }

            if (!shattered)
            {
                if (obs.Kind == ObstacleKind.BossCore || obs.Kind == ObstacleKind.BossShield)
                {
                    _audio.PlayBossHit();
                }
                else
                {
                    _audio.PlayBlockHit(obs.CurrentHp);
                }
                _corridor.SpawnShardBurst(hitPoint, obs.GetShardColor(), 3, 4.0f);
                Score += 8;
                return;
            }

            HandleObstacleShattered(obs, true);
        }

        private void HandleObstacleShattered(ObstacleEntity obs, bool allowChainExplosion)
        {
            TotalShatters++;
            SaveSystem.TotalShatters++;
            CheckMission(MissionType.ShatterObjects, 1, false);

            int feverMult = IsFeverActive ? 2 : 1;

            if (obs.Kind == ObstacleKind.CrystalPrism || obs.Kind == ObstacleKind.GoldenPrism)
            {
                bool isGolden = obs.Kind == ObstacleKind.GoldenPrism;
                int reward = obs.BallReward;
                CurrentBalls += reward;
                Streak++;
                int mult = GameConfig.GetMultiBallCount(Streak);
                if (mult >= 5) TryUnlockAchievement(AchievementId.StreakX5);
                if (mult >= 4 && CurrentMode == GameMode.MultiplayerDuel) _pendingSabotageOut = true;
                CheckMission(MissionType.ReachMultiplier, mult, true);

                int shardAdd = obs.ShardReward;
                ShardsEarnedThisRun += shardAdd;
                SaveSystem.PrismShards += shardAdd;
                Score += (isGolden ? 70 : 25) * mult * feverMult;

                AddFeverCharge(isGolden ? 20f : 10f);
                _audio.PlayPrismChime(Mathf.Min(7, Streak / 4));
                _corridor.SpawnShardBurst(obs.transform.position, obs.GetShardColor(), isGolden ? 12 : 9, 8.2f);
                if (isGolden)
                {
                    _corridor.SpawnShockwave(obs.transform.position, new Color(1f, 0.84f, 0.20f, 1f), 0.3f, 2.2f, 0.35f);
                }
                _ui.ShowFloatingMessage("+" + reward + (isGolden ? " ★" : ""), isGolden ? new Color(1f, 0.85f, 0.22f, 1f) : new Color(0.28f, 0.96f, 1f, 1f));
            }
            else if (obs.Kind == ObstacleKind.ExplosiveCube)
            {
                Score += 90 * feverMult;
                AddFeverCharge(15f);
                SaveSystem.TotalExplosions++;
                if (CurrentMode == GameMode.MultiplayerDuel) _pendingSabotageOut = true;
                CheckMission(MissionType.TriggerExplosions, 1, false);
                _audio.PlayExplosion();
                _cameraRig.AddShake(0.22f, 0.22f);
                _corridor.SpawnShardBurst(obs.transform.position, obs.GetShardColor(), 12, 10f);
                _ui.ShowFloatingMessage(Localization.Get("chain_boom"), new Color(1f, 0.50f, 0.16f, 1f));

                if (allowChainExplosion)
                {
                    int brokenInBlast = 0;
                    _corridor.DetonateExplosion(obs.transform.position, 5.2f, 6, (affected, affShattered) =>
                    {
                        if (affShattered)
                        {
                            brokenInBlast++;
                            HandleObstacleShattered(affected, false);
                        }
                    });
                    if (brokenInBlast >= 2)
                    {
                        TryUnlockAchievement(AchievementId.ChainMaster);
                    }
                }
            }
            else if (obs.Kind == ObstacleKind.PowerUpOrb)
            {
                ActivePowerUp = obs.GrantedPowerUp;
                PowerUpTimer = GameConfig.GetPowerUpDuration(SaveSystem.GetUpgradeLevel(UpgradeId.PowerDuration));
                Score += 60 * feverMult;
                _audio.PlayPowerUp();
                _corridor.SpawnShardBurst(obs.transform.position, obs.GetShardColor(), 10, 8.5f);
                _corridor.SpawnShockwave(obs.transform.position, obs.GetShardColor(), 0.3f, 2.5f, 0.38f);
                _ui.ShowFloatingMessage(GetPowerUpLabel(ActivePowerUp), obs.GetShardColor());
            }
            else if (obs.Kind == ObstacleKind.NumberedBlock || (obs.Kind == ObstacleKind.MovingGate && obs.MaxHp > 1) || obs.Kind == ObstacleKind.BossShield)
            {
                Score += 35 * obs.MaxHp * feverMult;
                AddFeverCharge(12f);
                CheckMission(MissionType.DestroyNumberedBlocks, 1, false);
                _audio.PlayGlassShatter(0.92f);
                _cameraRig.AddShake(0.11f, 0.14f);
                _corridor.SpawnShardBurst(obs.transform.position, obs.GetShardColor(), 10, 8.5f);
            }
            else if (obs.Kind == ObstacleKind.BossCore)
            {
                _audio.PlayExplosion();
                _corridor.SpawnShardBurst(obs.transform.position, obs.GetShardColor(), 14, 11f);
            }
            else
            {
                Score += 20 * feverMult;
                AddFeverCharge(6f);
                _audio.PlayGlassShatter(1.05f);
                _corridor.SpawnShardBurst(obs.transform.position, obs.GetShardColor(), 8, 7.5f);
            }
        }

        private void HandleBossDefeated(Vector3 bossPos, int zoneIndex)
        {
            BossesDefeatedThisRun++;
            SaveSystem.TotalBossesDefeated++;
            CurrentBalls += 12;
            ShardsEarnedThisRun += 15;
            SaveSystem.PrismShards += 15;
            Score += 500;

            int unlockedZone = Mathf.Clamp(zoneIndex + 1, 0, 4);
            if (unlockedZone > SaveSystem.HighestZoneUnlocked)
            {
                SaveSystem.HighestZoneUnlocked = unlockedZone;
            }
            SaveSystem.Save();

            CheckMission(MissionType.DefeatBosses, 1, false);
            TryUnlockAchievement(AchievementId.FirstBoss);
            if (RevivesUsed > 0)
            {
                TryUnlockAchievement(AchievementId.ReviveClutch);
            }

            _audio.PlayExplosion();
            _audio.PlayPowerUp();
            _cameraRig.AddShake(0.32f, 0.30f);
            _corridor.SpawnShockwave(bossPos, new Color(1f, 0.85f, 0.25f, 1f), 0.6f, 7.5f, 0.6f);
            _ui.ShowFloatingMessage(Localization.Get("boss_defeated"), new Color(1f, 0.86f, 0.25f, 1f));
        }

        private void AddFeverCharge(float amount)
        {
            if (IsFeverActive) return;
            FeverCharge = Mathf.Min(100f, FeverCharge + amount);
            if (FeverCharge >= 100f)
            {
                IsFeverActive = true;
                FeverTimer = GameConfig.GetFeverDuration(SaveSystem.GetUpgradeLevel(UpgradeId.PowerDuration));
                SaveSystem.TotalFevers++;
                if (CurrentMode == GameMode.MultiplayerDuel) _pendingSabotageOut = true;
                if (SaveSystem.TotalFevers >= 5) TryUnlockAchievement(AchievementId.FeverRush);
                CheckMission(MissionType.TriggerFever, 1, false);

                _audio.PlayFever();
                _corridor.SpawnShockwave(_cameraRig.EyePosition + Vector3.forward * 6f, new Color(0.28f, 1f, 0.92f, 1f), 0.5f, 6.5f, 0.5f);
                _ui.ShowFloatingMessage(Localization.Get("fever_active"), new Color(0.30f, 1f, 0.92f, 1f));
            }
        }

        private void CheckPlayerCollisions()
        {
            Vector3 playerPos = new Vector3(0f, 0.25f, _cameraRig.ForwardZ + 0.55f);
            const float playerRadius = 0.58f;
            List<ObstacleEntity> list = _corridor.ActiveObstacles;

            for (int i = 0; i < list.Count; i++)
            {
                ObstacleEntity obs = list[i];
                if (obs == null || obs.IsBroken || obs.PlayerPassed || obs.ManagedByBoss) continue;

                if (obs.transform.position.z + obs.HalfExtents.z < playerPos.z - 0.5f)
                {
                    obs.PlayerPassed = true;
                    continue;
                }

                if (obs.CheckPlayerCollision(playerPos, playerRadius))
                {
                    obs.PlayerPassed = true;
                    if (ShieldTimer > 0f || IsFeverActive)
                    {
                        obs.TakeDamage(999, true, out _);
                        _audio.PlayGlassShatter(1.1f);
                        _corridor.SpawnShardBurst(obs.transform.position, obs.GetShardColor(), 8, 9f);
                        continue;
                    }

                    obs.TakeDamage(999, true, out _);
                    _corridor.SpawnShardBurst(obs.transform.position, new Color(1f, 0.25f, 0.25f, 1f), 10, 9.5f);
                    OnPlayerCrash();
                    return;
                }
            }
        }

        private void OnPlayerCrash()
        {
            _audio.PlayCrash();
            _cameraRig.AddShake(0.42f, 0.35f);
            _ui.FlashDamageVignette();

            if (SaveSystem.HapticsEnabled)
            {
#if UNITY_ANDROID || UNITY_IOS
                Handheld.Vibrate();
#endif
            }

            Streak = 0;
            int penalty = GameConfig.GetCrashPenalty(SaveSystem.GetUpgradeLevel(UpgradeId.CrashArmor));
            CurrentBalls = Mathf.Max(0, CurrentBalls - penalty);
            _ui.ShowFloatingMessage("-" + penalty + " " + Localization.Get("balls"), new Color(1f, 0.30f, 0.30f, 1f));

            if (CurrentBalls <= 0)
            {
                _pendingDeathReason = "reason_crash";
                TriggerOutOfBallsOrCrashLoss();
            }
            else
            {
                ShieldTimer = 0.85f;
                RefreshHud();
            }
        }

        private void TriggerOutOfBallsOrCrashLoss()
        {
            ClearActiveBalls();
            RefreshHud();

            if (CurrentMode == GameMode.MultiplayerDuel)
            {
                FinishDuelMatch(false);
                return;
            }

            bool canRevive = RevivesUsed < GameConfig.MaxRevivesPerRun && _adManager.IsRewardedAdReady();
            if (canRevive)
            {
                Phase = GamePhase.ReviveOffer;
                _reviveCountdown = GameConfig.ReviveOfferDuration;
                _lastReviveWholeSec = Mathf.CeilToInt(_reviveCountdown);
                _ui.SetPhase(GamePhase.ReviveOffer);
                _ui.UpdateReviveCountdown(_reviveCountdown, GameConfig.ReviveOfferDuration);
            }
            else
            {
                FinalizeGameOver();
            }
        }

        private void FinishDuelMatch(bool localWon)
        {
            ClearActiveBalls();
            _corridor.SetRivalGhost(false, 0f, 0f, Color.white);

            RivalProfile rival = _multiplayer.Rival;
            int rivalScore = _multiplayer.LatestRival.Score;
            _multiplayer.EndMatch();

            int newElo = SaveSystem.ApplyDuelResult(localWon, rival.Elo, out int eloDelta);
            if (localWon)
            {
                ShardsEarnedThisRun += MultiplayerManager.DuelWinShardReward;
                SaveSystem.PrismShards += MultiplayerManager.DuelWinShardReward;
                _audio.PlayVictory();
            }
            else
            {
                _audio.PlayDefeat();
            }

            bool isNewRecord = Score > SaveSystem.BestScore;
            if (isNewRecord) SaveSystem.BestScore = Score;
            if (DistanceMeters > SaveSystem.BestDistance) SaveSystem.BestDistance = DistanceMeters;

            int xpEarned = Mathf.Max(30, Mathf.FloorToInt(DistanceMeters * 0.25f) + TotalShatters * 2 + (localWon ? 80 : 25));
            SaveSystem.AddAccountXp(xpEarned, out bool leveledUp, out int levelBonusShards);
            ShardsEarnedThisRun += levelBonusShards;
            SaveSystem.Save();

            if (_leaderboard != null)
            {
                _leaderboard.SubmitRun(CurrentMode, Score, newElo);
            }

            _lastRunSummary = new RunSummary
            {
                Score = Score,
                BestScore = SaveSystem.BestScore,
                IsNewRecord = isNewRecord,
                DistanceMeters = DistanceMeters,
                TotalShatters = TotalShatters,
                ShardsEarned = ShardsEarnedThisRun,
                RevivesUsed = RevivesUsed,
                BossesDefeated = BossesDefeatedThisRun,
                XpEarned = xpEarned,
                NewLevel = SaveSystem.AccountLevel,
                LeveledUp = leveledUp,
                Mode = CurrentMode,
                DailyChallengeBest = SaveSystem.GetTodayDailyBest(),
                DeathReasonKey = localWon ? "mp_victory" : "mp_defeat",
                IsDuel = true,
                DuelWon = localWon,
                RivalName = rival.Name,
                RivalScore = rivalScore,
                EloDelta = eloDelta,
                NewElo = newElo
            };

            Phase = GamePhase.GameOver;
            _ui.SetPhase(GamePhase.GameOver);
            _ui.PopulateGameOver(_lastRunSummary, !_doubleShardsClaimed && ShardsEarnedThisRun > 0 && _adManager.IsRewardedAdReady());
        }

        private void FinalizeGameOver()
        {
            _corridor.SetRivalGhost(false, 0f, 0f, Color.white);

            bool isNewRecord = false;
            if (CurrentMode == GameMode.DailyChallenge)
            {
                isNewRecord = SaveSystem.UpdateTodayDailyBest(Score);
                if (Score > SaveSystem.BestScore) SaveSystem.BestScore = Score;
            }
            else
            {
                isNewRecord = Score > SaveSystem.BestScore;
                if (isNewRecord) SaveSystem.BestScore = Score;
            }

            if (DistanceMeters > SaveSystem.BestDistance)
            {
                SaveSystem.BestDistance = DistanceMeters;
            }

            int xpEarned = Mathf.Max(15, Mathf.FloorToInt(DistanceMeters * 0.25f) + TotalShatters * 2 + BossesDefeatedThisRun * 60);
            SaveSystem.AddAccountXp(xpEarned, out bool leveledUp, out int levelBonusShards);
            ShardsEarnedThisRun += levelBonusShards;
            SaveSystem.Save();

            if (_leaderboard != null)
            {
                _leaderboard.SubmitRun(CurrentMode, Score, SaveSystem.PvpElo);
            }

            _lastRunSummary = new RunSummary
            {
                Score = Score,
                BestScore = SaveSystem.BestScore,
                IsNewRecord = isNewRecord,
                DistanceMeters = DistanceMeters,
                TotalShatters = TotalShatters,
                ShardsEarned = ShardsEarnedThisRun,
                RevivesUsed = RevivesUsed,
                BossesDefeated = BossesDefeatedThisRun,
                XpEarned = xpEarned,
                NewLevel = SaveSystem.AccountLevel,
                LeveledUp = leveledUp,
                Mode = CurrentMode,
                DailyChallengeBest = SaveSystem.GetTodayDailyBest(),
                DeathReasonKey = _pendingDeathReason,
                IsDuel = false
            };

            Phase = GamePhase.GameOver;
            _ui.SetPhase(GamePhase.GameOver);
            _ui.PopulateGameOver(
                _lastRunSummary,
                !_doubleShardsClaimed && ShardsEarnedThisRun > 0 && _adManager.IsRewardedAdReady()
            );
        }

        private void CheckMission(MissionType type, int amount, bool isPeak)
        {
            int reward = SaveSystem.AdvanceAllMissionSlots(type, amount, isPeak, out int completed);
            if (completed > 0)
            {
                ShardsEarnedThisRun += reward;
                _audio.PlayPowerUp();
                _ui.ShowFloatingMessage(Localization.Get("mission_done") + " +" + reward + " ◆", new Color(1f, 0.85f, 0.25f, 1f));
            }
        }

        private void TryUnlockAchievement(AchievementId id)
        {
            if (SaveSystem.UnlockAchievement(id))
            {
                _audio.PlayPowerUp();
                _ui.ShowFloatingMessage(Localization.Get("ach_unlocked"), new Color(0.95f, 0.78f, 0.25f, 1f));
            }
        }

        private void RefreshHud()
        {
            DifficultySnapshot diff = GameConfig.EvaluateDifficulty(DistanceMeters, ElapsedRunTime);
            bool isDuel = CurrentMode == GameMode.MultiplayerDuel && _multiplayer != null;
            _ui.UpdateHud(
                Score,
                CurrentBalls,
                Streak,
                diff.ZoneIndex,
                ActivePowerUp,
                PowerUpTimer,
                ShieldTimer,
                FeverCharge,
                IsFeverActive,
                _boss.IsActive,
                _boss.BossHpRatio,
                _boss.AttackWarningRatio,
                isDuel,
                isDuel ? _multiplayer.TimeRemaining : 0f,
                isDuel ? _multiplayer.Rival.Name : "",
                isDuel ? _multiplayer.LatestRival.Score : 0,
                isDuel ? (_multiplayer.LatestRival.Distance - DistanceMeters) : 0f
            );
        }

        private void ReleaseBall(ProjectileBall ball)
        {
            _ballPool.Release(ball);
        }

        private void ClearActiveBalls()
        {
            for (int i = _activeBalls.Count - 1; i >= 0; i--)
            {
                _ballPool.Release(_activeBalls[i]);
            }
            _activeBalls.Clear();
        }

        private string GetPowerUpLabel(PowerUpKind kind)
        {
            switch (kind)
            {
                case PowerUpKind.Piercing: return Localization.Get("piercing_active");
                case PowerUpKind.SlowMo: return Localization.Get("slowmo_active");
                case PowerUpKind.MegaBall: return Localization.Get("megaball_active");
                case PowerUpKind.SplitShot: return Localization.Get("split_active");
                default: return "";
            }
        }
    }
}
