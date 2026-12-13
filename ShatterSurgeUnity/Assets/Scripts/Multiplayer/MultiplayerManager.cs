using System;
using UnityEngine;

namespace ShatterSurge
{
    public class SimulatedRivalTransport : IMultiplayerTransport
    {
        private static readonly string[] BotNames = new string[]
        {
            "MertNova", "SelinX", "AresPulse", "EgeKristal", "LinaFrost", "BoraSurge", "DenizAce", "MayaVoid"
        };

        private System.Random _rng;
        private float _elapsed;
        private float _scoreAccum;
        private float _distanceAccum;
        private int _balls;
        private bool _alive;
        private float _nextSabotageTime;
        private int _sabotageCounter;
        private bool _pendingSabotage;

        public bool IsConnected { get; private set; }
        public RivalProfile RemoteProfile { get; private set; }

        public void StartSession(int roomSeed, RivalProfile localProfile)
        {
            _rng = new System.Random(roomSeed ^ 0x5A17);
            int eloOffset = _rng.Next(-110, 125);
            int rivalElo = Mathf.Max(400, localProfile.Elo + eloOffset);
            float skill = Mathf.Clamp(0.85f + (rivalElo - 900) * 0.00045f, 0.78f, 1.38f);

            RemoteProfile = new RivalProfile
            {
                Name = BotNames[_rng.Next(0, BotNames.Length)],
                AvatarIndex = _rng.Next(0, SaveSystem.AvatarColors.Length),
                Elo = rivalElo,
                SkillFactor = skill
            };

            _elapsed = 0f;
            _scoreAccum = 0f;
            _distanceAccum = 0f;
            _balls = 25;
            _alive = true;
            _sabotageCounter = 0;
            _pendingSabotage = false;
            _nextSabotageTime = 11f + (float)_rng.NextDouble() * 8f;
            IsConnected = true;
        }

        public void Step(float dt)
        {
            if (!IsConnected || !_alive) return;
            _elapsed += dt;

            DifficultySnapshot diff = GameConfig.EvaluateDifficulty(_distanceAccum, _elapsed);
            float skill = RemoteProfile.SkillFactor;

            // Simulated rival advances & scores realistically with slight variance
            _distanceAccum += diff.Speed * (0.94f + 0.08f * skill) * dt;
            float scoreRate = (24f + diff.ZoneIndex * 16f) * skill;
            _scoreAccum += scoreRate * dt;

            // Occasional simulated ammo fluctuation & late-game attrition
            if (_elapsed > 14f && _rng.NextDouble() < dt * 0.14f)
            {
                int delta = _rng.NextDouble() < (0.58f * skill) ? 2 : -4;
                _balls = Mathf.Max(0, _balls + delta);
                if (_balls == 0) _alive = false;
            }

            if (_elapsed >= _nextSabotageTime && _alive)
            {
                _nextSabotageTime = _elapsed + 12f + (float)_rng.NextDouble() * 9f;
                _sabotageCounter++;
                _pendingSabotage = true;
            }
        }

        public void SendSnapshot(DuelSnapshot local, bool triggerSabotage)
        {
            // AI rival reacts subtly to player sabotage by losing a few balls
            if (triggerSabotage && _alive)
            {
                _balls = Mathf.Max(0, _balls - 3);
                if (_balls == 0) _alive = false;
            }
        }

        public bool PollRemote(out DuelSnapshot remote, out bool receivedSabotage)
        {
            remote = new DuelSnapshot
            {
                Score = Mathf.FloorToInt(_scoreAccum),
                Distance = _distanceAccum,
                Balls = _balls,
                IsAlive = _alive,
                SabotageCounter = _sabotageCounter
            };
            receivedSabotage = _pendingSabotage;
            _pendingSabotage = false;
            return IsConnected;
        }

        public void StopSession()
        {
            IsConnected = false;
        }
    }

    public class MultiplayerManager : MonoBehaviour
    {
        public const float DuelDurationSeconds = 90.0f;
        public const int DuelWinShardReward = 40;

        public DuelState State { get; private set; }
        public bool IsLanMatch { get; private set; }
        public string RoomCode { get; private set; }
        public int MatchSeed { get; private set; }
        public float TimeRemaining { get; private set; }
        public DuelSnapshot LatestRival { get; private set; }
        public RivalProfile Rival { get { return _transport != null ? _transport.RemoteProfile : default(RivalProfile); } }

        private IMultiplayerTransport _transport;
        private float _syncTimer;
        private float _sabotageCooldown;

        public void StartQuickMatch(int customSeed = -1)
        {
            IsLanMatch = false;
            MatchSeed = customSeed >= 0 ? customSeed : Environment.TickCount;
            RoomCode = "QM-" + (Mathf.Abs(MatchSeed) % 9000 + 1000);
            BeginTransport(new SimulatedRivalTransport());
        }

        public void StartLanMatch(bool isHost, string remoteIp, int listenPort, int remotePort, int sharedSeed = 202612)
        {
            IsLanMatch = true;
            MatchSeed = sharedSeed;
            RoomCode = "LAN-" + listenPort;
            BeginTransport(new LanUdpTransport(listenPort, remoteIp, remotePort));
        }

        private void BeginTransport(IMultiplayerTransport transport)
        {
            if (_transport != null) _transport.StopSession();
            _transport = transport;

            RivalProfile local = new RivalProfile
            {
                Name = SaveSystem.PlayerName,
                AvatarIndex = SaveSystem.PlayerAvatarIndex,
                Elo = SaveSystem.PvpElo,
                SkillFactor = 1f
            };
            _transport.StartSession(MatchSeed, local);

            State = DuelState.InMatch;
            TimeRemaining = DuelDurationSeconds;
            LatestRival = new DuelSnapshot { Score = 0, Distance = 0f, Balls = 25, IsAlive = true };
            _syncTimer = 0f;
            _sabotageCooldown = 0f;
        }

        public bool StepMatch(
            float dt,
            DuelSnapshot localSnapshot,
            bool wantSabotage,
            out bool receivedSabotage,
            out bool matchEnded,
            out bool localWon)
        {
            receivedSabotage = false;
            matchEnded = false;
            localWon = false;

            if (State != DuelState.InMatch || _transport == null) return false;

            TimeRemaining = Mathf.Max(0f, TimeRemaining - dt);
            if (_sabotageCooldown > 0f) _sabotageCooldown = Mathf.Max(0f, _sabotageCooldown - dt);

            _transport.Step(dt);

            bool sendSabotageNow = false;
            if (wantSabotage && _sabotageCooldown <= 0f)
            {
                sendSabotageNow = true;
                _sabotageCooldown = 6.0f;
            }

            _syncTimer -= dt;
            if (_syncTimer <= 0f || sendSabotageNow || !localSnapshot.IsAlive)
            {
                _syncTimer = 0.2f;
                _transport.SendSnapshot(localSnapshot, sendSabotageNow);
            }

            if (_transport.PollRemote(out DuelSnapshot remote, out bool gotSabotage))
            {
                LatestRival = remote;
                receivedSabotage = gotSabotage;
            }

            // Determine match end conditions
            if (!localSnapshot.IsAlive)
            {
                matchEnded = true;
                localWon = !LatestRival.IsAlive && localSnapshot.Score > LatestRival.Score;
                State = DuelState.Finished;
            }
            else if (!LatestRival.IsAlive)
            {
                matchEnded = true;
                localWon = true;
                State = DuelState.Finished;
            }
            else if (TimeRemaining <= 0f)
            {
                matchEnded = true;
                localWon = localSnapshot.Score >= LatestRival.Score;
                State = DuelState.Finished;
            }

            return sendSabotageNow;
        }

        public void EndMatch()
        {
            if (_transport != null)
            {
                _transport.StopSession();
                _transport = null;
            }
            State = DuelState.Idle;
        }

        private void OnDestroy()
        {
            EndMatch();
        }
    }
}
