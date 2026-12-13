using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShatterSurge
{
    public class BossController : MonoBehaviour
    {
        public bool IsActive { get; private set; }
        public int ActiveZoneIndex { get; private set; }
        public float BossHpRatio
        {
            get
            {
                if (!IsActive || _core == null || _core.MaxHp <= 0) return 0f;
                return Mathf.Clamp01((float)_core.CurrentHp / _core.MaxHp);
            }
        }
        public float AttackWarningRatio { get; private set; }

        private CorridorGenerator _corridor;
        private ProceduralAudio _audio;
        private ObstacleEntity _core;
        private readonly List<ObstacleEntity> _shields = new List<ObstacleEntity>();

        private float _orbitAngle;
        private float _attackTimer;
        private float _attackCooldown;
        private bool _warnPlayed;
        private float _prismSupplyTimer;

        public void Initialize(CorridorGenerator corridor, ProceduralAudio audio)
        {
            _corridor = corridor;
            _audio = audio;
        }

        public void ResetBoss()
        {
            if (_core != null)
            {
                _corridor.ReleaseExternalObstacle(_core);
                _core = null;
            }
            for (int i = _shields.Count - 1; i >= 0; i--)
            {
                _corridor.ReleaseExternalObstacle(_shields[i]);
            }
            _shields.Clear();
            IsActive = false;
            AttackWarningRatio = 0f;
        }

        public void StartBossEncounter(int zoneIndex, float playerZ)
        {
            ResetBoss();
            IsActive = true;
            ActiveZoneIndex = zoneIndex;
            _orbitAngle = 0f;
            _attackCooldown = Mathf.Max(3.4f, 5.4f - zoneIndex * 0.4f);
            _attackTimer = _attackCooldown * 0.7f;
            _prismSupplyTimer = 2.6f;
            _warnPlayed = false;
            AttackWarningRatio = 0f;

            // Clear non-boss obstacles right ahead for a clean arena
            _corridor.ClearAheadForRevive(playerZ, 26f);

            int coreHp = 12 + zoneIndex * 8;
            Vector3 corePos = new Vector3(0f, 0.35f, playerZ + 18.5f);
            _core = _corridor.SpawnManagedObstacle(
                ObstacleKind.BossCore,
                corePos,
                new Vector3(1.65f, 1.85f, 1.65f),
                coreHp,
                0
            );

            int shieldCount = 3 + Mathf.Min(2, zoneIndex);
            int shieldHp = 3 + zoneIndex * 2;
            for (int i = 0; i < shieldCount; i++)
            {
                ObstacleEntity sh = _corridor.SpawnManagedObstacle(
                    ObstacleKind.BossShield,
                    corePos,
                    new Vector3(1.05f, 1.05f, 0.55f),
                    shieldHp,
                    0
                );
                _shields.Add(sh);
            }

            _corridor.SpawnShockwave(corePos, new Color(1f, 0.25f, 0.55f, 1f), 0.8f, 6.0f, 0.55f);
            _audio.PlayBossWarn();
        }

        public void Step(float playerZ, float dt, float elapsedTime, Action<Vector3, int> onBossDefeated)
        {
            if (!IsActive || _core == null) return;

            if (_core.IsBroken)
            {
                Vector3 deathPos = _core.transform.position;
                _corridor.ReleaseExternalObstacle(_core);
                _core = null;

                for (int i = _shields.Count - 1; i >= 0; i--)
                {
                    ObstacleEntity sh = _shields[i];
                    if (sh != null && !sh.IsBroken)
                    {
                        _corridor.SpawnShardBurst(sh.transform.position, sh.GetShardColor(), 6, 8f);
                        _corridor.SpawnShockwave(sh.transform.position, new Color(1f, 0.7f, 0.25f, 1f), 0.3f, 2.4f, 0.35f);
                    }
                    _corridor.ReleaseExternalObstacle(sh);
                }
                _shields.Clear();
                IsActive = false;
                AttackWarningRatio = 0f;

                if (onBossDefeated != null) onBossDefeated(deathPos, ActiveZoneIndex);
                return;
            }

            float swayX = Mathf.Sin(elapsedTime * 1.15f) * 1.15f;
            float swayY = 0.35f + Mathf.Cos(elapsedTime * 0.9f) * 0.35f;
            Vector3 corePos = new Vector3(swayX, swayY, playerZ + 18.5f);
            _core.SetWorldPosition(corePos);
            _core.Step(elapsedTime, dt);

            // Orbit shields
            _orbitAngle += (1.55f + ActiveZoneIndex * 0.2f) * dt;
            for (int i = _shields.Count - 1; i >= 0; i--)
            {
                ObstacleEntity sh = _shields[i];
                if (sh == null || sh.IsBroken)
                {
                    _corridor.ReleaseExternalObstacle(sh);
                    _shields.RemoveAt(i);
                    continue;
                }

                float angle = _orbitAngle + (i * Mathf.PI * 2f / Mathf.Max(1, _shields.Count));
                Vector3 offset = new Vector3(Mathf.Cos(angle) * 2.25f, Mathf.Sin(angle) * 1.65f, -1.25f);
                sh.SetWorldPosition(corePos + offset);
                sh.Step(elapsedTime, dt);
            }

            // Periodic supply prisms so player doesn't softlock out of ammo during Boss
            _prismSupplyTimer -= dt;
            if (_prismSupplyTimer <= 0f)
            {
                _prismSupplyTimer = 3.2f;
                float px = UnityEngine.Random.value > 0.5f ? -2.35f : 2.35f;
                _corridor.SpawnQuickObstacle(
                    ObstacleKind.CrystalPrism,
                    new Vector3(px, UnityEngine.Random.Range(-0.4f, 0.9f), playerZ + 28f),
                    new Vector3(0.62f, 0.72f, 0.62f),
                    1,
                    3
                );
            }

            // Boss Attack Telegraph & Wave Launch
            _attackTimer -= dt;
            const float warnWindow = 1.4f;
            if (_attackTimer <= warnWindow && _attackTimer > 0f)
            {
                AttackWarningRatio = 1f - (_attackTimer / warnWindow);
                if (!_warnPlayed)
                {
                    _warnPlayed = true;
                    _audio.PlayBossWarn();
                    _corridor.SpawnShockwave(corePos, new Color(1f, 0.4f, 0.15f, 1f), 0.6f, 3.8f, 0.45f);
                }
            }
            else if (_attackTimer <= 0f)
            {
                _attackTimer = _attackCooldown;
                _warnPlayed = false;
                AttackWarningRatio = 0f;

                int wallHp = Mathf.Clamp(2 + ActiveZoneIndex, 2, 6);
                _corridor.SpawnQuickObstacle(
                    ObstacleKind.NumberedBlock,
                    new Vector3(0f, 0.15f, corePos.z - 2.0f),
                    new Vector3(2.15f, 2.55f, 0.52f),
                    wallHp,
                    0
                );
            }
            else
            {
                AttackWarningRatio = 0f;
            }
        }
    }
}
