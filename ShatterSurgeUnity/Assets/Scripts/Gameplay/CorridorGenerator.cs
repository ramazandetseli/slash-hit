using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShatterSurge
{
    public class CorridorGenerator : MonoBehaviour
    {
        private const int RingCount = 22;
        private const float RingSpacing = 5.0f;
        private const int MaxActiveShards = 96;
        private const int MaxActiveShockwaves = 14;

        public readonly List<ObstacleEntity> ActiveObstacles = new List<ObstacleEntity>();
        private readonly List<ShatterShard> _activeShards = new List<ShatterShard>();
        private readonly List<ShockwaveEffect> _activeShockwaves = new List<ShockwaveEffect>();
        private readonly List<Transform> _rings = new List<Transform>();
        private readonly List<Transform> _floorTiles = new List<Transform>();

        private ComponentPool<ObstacleEntity> _obstaclePool;
        private ComponentPool<ShatterShard> _shardPool;
        private ComponentPool<ShockwaveEffect> _shockwavePool;

        private Material _ringMat;
        private Material _wallMat;
        private Transform _corridorRoot;
        private Transform _obstacleRoot;
        private Transform _shardRoot;
        private Transform _fxRoot;
        private GameObject _rivalGhostObj;
        private Material _rivalGhostMat;

        private float _nextWaveZ;
        private int _waveIndex;
        private System.Random _waveRng = new System.Random();
        private float _goldenPrismChance = 0.06f;

        private ZonePalette _currentPalette;
        private Color _lerpedFog;
        private Color _lerpedWall;
        private Color _lerpedRing;

        public void Initialize()
        {
            if (_corridorRoot != null) return;

            _corridorRoot = new GameObject("CorridorRoot").transform;
            _corridorRoot.SetParent(transform, false);

            _obstacleRoot = new GameObject("ObstacleRoot").transform;
            _obstacleRoot.SetParent(transform, false);

            _shardRoot = new GameObject("ShardRoot").transform;
            _shardRoot.SetParent(transform, false);

            _fxRoot = new GameObject("FxRoot").transform;
            _fxRoot.SetParent(transform, false);

            _obstaclePool = new ComponentPool<ObstacleEntity>(() =>
            {
                GameObject go = new GameObject("Obstacle");
                ObstacleEntity ent = go.AddComponent<ObstacleEntity>();
                ent.EnsureComponents();
                return ent;
            }, _obstacleRoot, 42);

            _shardPool = new ComponentPool<ShatterShard>(() =>
            {
                GameObject go = new GameObject("Shard");
                ShatterShard s = go.AddComponent<ShatterShard>();
                s.EnsureVisuals();
                return s;
            }, _shardRoot, 56);

            _shockwavePool = new ComponentPool<ShockwaveEffect>(() =>
            {
                GameObject go = new GameObject("Shockwave");
                ShockwaveEffect sw = go.AddComponent<ShockwaveEffect>();
                sw.EnsureVisuals();
                return sw;
            }, _fxRoot, 10);

            _rivalGhostObj = new GameObject("RivalGhostMarker");
            _rivalGhostObj.transform.SetParent(_fxRoot, false);
            MeshFilter rmf = _rivalGhostObj.AddComponent<MeshFilter>();
            rmf.sharedMesh = MeshFactory.GetDiamondMesh();
            MeshRenderer rmr = _rivalGhostObj.AddComponent<MeshRenderer>();
            rmr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rmr.receiveShadows = false;
            _rivalGhostMat = MaterialFactory.CreateTransparent("RivalGhost", new Color(1f, 0.35f, 0.55f, 0.72f), 0.9f, new Color(1f, 0.25f, 0.45f, 1f));
            rmr.sharedMaterial = _rivalGhostMat;
            _rivalGhostObj.transform.localScale = new Vector3(0.45f, 0.55f, 0.45f);
            _rivalGhostObj.SetActive(false);

            _currentPalette = GameConfig.GetPaletteForZone(0);
            _lerpedFog = _currentPalette.SkyFogColor;
            _lerpedWall = _currentPalette.TunnelWallColor;
            _lerpedRing = _currentPalette.TunnelRingColor;

            _wallMat = MaterialFactory.CreateOpaque("TunnelWall", _lerpedWall, 0.35f, 0.65f, Color.black);
            _ringMat = MaterialFactory.CreateOpaque("TunnelRing", _lerpedRing, 0.7f, 0.85f, _lerpedRing * 0.35f);

            Mesh ringMesh = MeshFactory.GetTunnelRingMesh(4.1f, 3.1f, 0.25f, 0.20f);
            Mesh cubeMesh = MeshFactory.GetCubeMesh();

            for (int i = 0; i < RingCount; i++)
            {
                GameObject ring = new GameObject("Ring_" + i);
                ring.transform.SetParent(_corridorRoot, false);
                ring.transform.position = new Vector3(0f, 0f, i * RingSpacing);
                MeshFilter mf = ring.AddComponent<MeshFilter>();
                mf.sharedMesh = ringMesh;
                MeshRenderer mr = ring.AddComponent<MeshRenderer>();
                mr.sharedMaterial = _ringMat;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.receiveShadows = false;
                _rings.Add(ring.transform);

                GameObject floor = new GameObject("Floor_" + i);
                floor.transform.SetParent(_corridorRoot, false);
                floor.transform.position = new Vector3(0f, -3.15f, i * RingSpacing + RingSpacing * 0.5f);
                floor.transform.localScale = new Vector3(7.4f, 0.16f, RingSpacing - 0.15f);
                MeshFilter fmf = floor.AddComponent<MeshFilter>();
                fmf.sharedMesh = cubeMesh;
                MeshRenderer fmr = floor.AddComponent<MeshRenderer>();
                fmr.sharedMaterial = _wallMat;
                fmr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                fmr.receiveShadows = false;
                _floorTiles.Add(floor.transform);
            }

            ApplyEnvironmentColors(1f);
        }

        public void ResetCorridor(float startZ, int seed = -1, int startZoneIndex = 0, float goldenPrismChance = 0.06f)
        {
            for (int i = ActiveObstacles.Count - 1; i >= 0; i--)
            {
                _obstaclePool.Release(ActiveObstacles[i]);
            }
            ActiveObstacles.Clear();

            for (int i = _activeShards.Count - 1; i >= 0; i--)
            {
                _shardPool.Release(_activeShards[i]);
            }
            _activeShards.Clear();

            for (int i = _activeShockwaves.Count - 1; i >= 0; i--)
            {
                _shockwavePool.Release(_activeShockwaves[i]);
            }
            _activeShockwaves.Clear();

            float snapped = Mathf.Floor(startZ / RingSpacing) * RingSpacing;
            for (int i = 0; i < _rings.Count; i++)
            {
                float z = snapped + i * RingSpacing;
                _rings[i].position = new Vector3(0f, 0f, z);
                _floorTiles[i].position = new Vector3(0f, -3.15f, z + RingSpacing * 0.5f);
            }

            _waveRng = seed >= 0 ? new System.Random(seed) : new System.Random(Environment.TickCount);
            _goldenPrismChance = goldenPrismChance;
            _waveIndex = 0;
            _nextWaveZ = startZ + 22f;
            _currentPalette = GameConfig.GetPaletteForZone(startZoneIndex);
            _lerpedFog = _currentPalette.SkyFogColor;
            _lerpedWall = _currentPalette.TunnelWallColor;
            _lerpedRing = _currentPalette.TunnelRingColor;
            ApplyEnvironmentColors(1f);
        }

        public void Step(float playerZ, float elapsedTime, float dt, DifficultySnapshot diff, bool spawnGameplayWaves, bool bossActive)
        {
            float recycleBehindZ = playerZ - RingSpacing * 1.5f;
            float span = RingCount * RingSpacing;

            for (int i = 0; i < _rings.Count; i++)
            {
                if (_rings[i].position.z < recycleBehindZ)
                {
                    _rings[i].position += new Vector3(0f, 0f, span);
                    _floorTiles[i].position += new Vector3(0f, 0f, span);
                }
            }

            _currentPalette = GameConfig.GetPaletteForZone(diff.ZoneIndex);
            ApplyEnvironmentColors(dt * 2.2f);

            if (spawnGameplayWaves && !bossActive)
            {
                if (_nextWaveZ < playerZ + 20f) _nextWaveZ = playerZ + 24f;
                while (_nextWaveZ < playerZ + 92f)
                {
                    SpawnWave(_nextWaveZ, diff);
                    _nextWaveZ += diff.WaveSpacing;
                    _waveIndex++;
                }
            }

            for (int i = ActiveObstacles.Count - 1; i >= 0; i--)
            {
                ObstacleEntity obs = ActiveObstacles[i];
                if (obs.ManagedByBoss) continue;

                if (obs.IsBroken || obs.transform.position.z < playerZ - 6f)
                {
                    ActiveObstacles.RemoveAt(i);
                    _obstaclePool.Release(obs);
                    continue;
                }
                obs.Step(elapsedTime, dt);
            }

            for (int i = _activeShards.Count - 1; i >= 0; i--)
            {
                if (!_activeShards[i].Step(dt))
                {
                    _activeShards.RemoveAt(i);
                }
            }

            for (int i = _activeShockwaves.Count - 1; i >= 0; i--)
            {
                if (!_activeShockwaves[i].Step(dt))
                {
                    _activeShockwaves.RemoveAt(i);
                }
            }
        }

        public ObstacleEntity SpawnManagedObstacle(ObstacleKind kind, Vector3 pos, Vector3 size, int hp, int ballReward)
        {
            ObstacleEntity ent = _obstaclePool.Get();
            ent.Setup(kind, pos, size, hp, ballReward, _currentPalette, false, default(Vector3), 0f, 0f, 0f, PowerUpKind.None, 0f, 1, true);
            ActiveObstacles.Add(ent);
            return ent;
        }

        public void ReleaseExternalObstacle(ObstacleEntity ent)
        {
            if (ent == null) return;
            ActiveObstacles.Remove(ent);
            _obstaclePool.Release(ent);
        }

        public void SpawnQuickObstacle(ObstacleKind kind, Vector3 pos, Vector3 size, int hp, int ballReward)
        {
            SpawnObstacle(kind, pos, size, hp, ballReward);
        }

        public void SpawnSabotageBlock(float playerZ, int hp)
        {
            Vector3 pos = new Vector3(0f, 0.2f, playerZ + 24f);
            SpawnObstacle(ObstacleKind.NumberedBlock, pos, new Vector3(2.05f, 2.5f, 0.65f), Mathf.Max(2, hp), 0);
            SpawnShockwave(pos, new Color(1f, 0.18f, 0.45f, 1f), 0.4f, 3.2f, 0.4f);
        }

        public void SetRivalGhost(bool visible, float rivalZ, float playerZ, Color avatarColor)
        {
            if (_rivalGhostObj == null) return;
            _rivalGhostObj.SetActive(visible);
            if (!visible) return;

            float relZ = Mathf.Clamp(rivalZ - playerZ, -3f, 55f);
            _rivalGhostObj.transform.position = new Vector3(2.2f, 1.45f, playerZ + Mathf.Max(4.5f, relZ));
            _rivalGhostObj.transform.Rotate(0f, 120f * Time.deltaTime, 0f, Space.Self);
            if (_rivalGhostMat != null)
            {
                MaterialFactory.SetBaseColor(_rivalGhostMat, new Color(avatarColor.r, avatarColor.g, avatarColor.b, 0.78f));
                MaterialFactory.ApplyEmission(_rivalGhostMat, avatarColor * 0.7f);
            }
        }

        public void ClearAheadForRevive(float playerZ, float clearDistance = 32f)
        {
            for (int i = ActiveObstacles.Count - 1; i >= 0; i--)
            {
                ObstacleEntity obs = ActiveObstacles[i];
                if (obs.ManagedByBoss) continue;

                float z = obs.transform.position.z;
                if (z >= playerZ - 3f && z <= playerZ + clearDistance)
                {
                    if (obs.Kind != ObstacleKind.CrystalPrism && obs.Kind != ObstacleKind.GoldenPrism)
                    {
                        SpawnShardBurst(obs.transform.position, obs.GetShardColor(), 5, 6.5f);
                        ActiveObstacles.RemoveAt(i);
                        _obstaclePool.Release(obs);
                    }
                }
            }
        }

        public int DetonateExplosion(Vector3 center, float radius, int damage, Action<ObstacleEntity, bool> onAffected)
        {
            SpawnShockwave(center, new Color(1.0f, 0.48f, 0.12f, 1f), 0.5f, radius * 1.1f, 0.45f);
            int hitCount = 0;
            float rSq = radius * radius;

            for (int i = 0; i < ActiveObstacles.Count; i++)
            {
                ObstacleEntity obs = ActiveObstacles[i];
                if (obs == null || obs.IsBroken || obs.Kind == ObstacleKind.ObsidianPillar) continue;

                if ((obs.transform.position - center).sqrMagnitude <= rSq)
                {
                    if (obs.TakeDamage(damage, false, out bool shattered))
                    {
                        hitCount++;
                        if (onAffected != null) onAffected(obs, shattered);
                    }
                }
            }
            return hitCount;
        }

        public void SpawnShockwave(Vector3 pos, Color color, float startRadius, float endRadius, float duration)
        {
            if (SaveSystem.GraphicsQualityLevel == GraphicsQuality.Low) return;
            if (_activeShockwaves.Count >= MaxActiveShockwaves)
            {
                ShockwaveEffect oldest = _activeShockwaves[0];
                _activeShockwaves.RemoveAt(0);
                _shockwavePool.Release(oldest);
            }
            ShockwaveEffect sw = _shockwavePool.Get();
            sw.Play(pos, color, startRadius, endRadius, duration, ReleaseShockwave);
            _activeShockwaves.Add(sw);
        }

        public void SpawnShardBurst(Vector3 center, Color color, int count, float force = 7.5f)
        {
            GraphicsQuality gfx = SaveSystem.GraphicsQualityLevel;
            int cap = gfx == GraphicsQuality.Low ? 30 : (gfx == GraphicsQuality.Medium ? 64 : MaxActiveShards);
            int actualCount = gfx == GraphicsQuality.Low ? Mathf.Max(2, count / 2) : count;

            for (int i = 0; i < actualCount; i++)
            {
                if (_activeShards.Count >= cap)
                {
                    ShatterShard oldest = _activeShards[0];
                    _activeShards.RemoveAt(0);
                    _shardPool.Release(oldest);
                }

                ShatterShard shard = _shardPool.Get();
                Vector3 dir = new Vector3(
                    UnityEngine.Random.Range(-1f, 1f),
                    UnityEngine.Random.Range(-0.25f, 1.15f),
                    UnityEngine.Random.Range(-0.6f, 0.9f)
                ).normalized;

                Vector3 vel = dir * UnityEngine.Random.Range(force * 0.55f, force * 1.25f);
                float s = UnityEngine.Random.Range(0.22f, 0.44f);
                shard.Launch(center + dir * 0.2f, vel, new Vector3(s, s * 1.25f, s), color, UnityEngine.Random.Range(0.45f, 0.72f), ReleaseShard);
                _activeShards.Add(shard);
            }
        }

        private void ReleaseShard(ShatterShard shard)
        {
            _shardPool.Release(shard);
        }

        private void ReleaseShockwave(ShockwaveEffect sw)
        {
            _shockwavePool.Release(sw);
        }

        private void ApplyEnvironmentColors(float t)
        {
            float clamped = Mathf.Clamp01(t);
            _lerpedFog = Color.Lerp(_lerpedFog, _currentPalette.SkyFogColor, clamped);
            _lerpedWall = Color.Lerp(_lerpedWall, _currentPalette.TunnelWallColor, clamped);
            _lerpedRing = Color.Lerp(_lerpedRing, _currentPalette.TunnelRingColor, clamped);

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = _lerpedFog;
            RenderSettings.fogStartDistance = 24f;
            RenderSettings.fogEndDistance = 98f;

            Camera cam = Camera.main;
            if (cam != null)
            {
                cam.backgroundColor = _lerpedFog;
            }

            MaterialFactory.SetBaseColor(_wallMat, _lerpedWall);
            MaterialFactory.SetBaseColor(_ringMat, _lerpedRing);
            MaterialFactory.ApplyEmission(_ringMat, _lerpedRing * 0.35f);
        }

        private float NextFloat()
        {
            return (float)_waveRng.NextDouble();
        }

        private float NextRange(float min, float max)
        {
            return min + (float)_waveRng.NextDouble() * (max - min);
        }

        private int NextRangeInt(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive) return minInclusive;
            return _waveRng.Next(minInclusive, maxExclusive);
        }

        private void SpawnWave(float z, DifficultySnapshot diff)
        {
            int zone = diff.ZoneIndex;
            int roll = NextRangeInt(0, 100);

            if (_waveIndex == 0)
            {
                SpawnTwinPrisms(z, diff.PrismRewardBalls);
                return;
            }
            if (_waveIndex == 1)
            {
                SpawnSingleGlassWithSidePrism(z, diff.PrismRewardBalls);
                return;
            }
            if (_waveIndex == 2)
            {
                SpawnExplosiveWallWave(z, diff);
                return;
            }

            // Periodic Power-Up Orb (includes SplitShot!)
            if (_waveIndex % 6 == 4)
            {
                PowerUpKind pKind = (PowerUpKind)NextRangeInt(1, 5);
                SpawnObstacle(ObstacleKind.PowerUpOrb, new Vector3(NextRange(-1.7f, 1.7f), NextRange(-0.2f, 0.9f), z),
                    new Vector3(0.7f, 0.7f, 0.7f), 1, 0, false, default(Vector3), 0f, 0f, 0f, pKind);
            }

            if (zone == 0)
            {
                if (roll < 28) SpawnTwinPrisms(z, diff.PrismRewardBalls);
                else if (roll < 55) SpawnSingleGlassWithSidePrism(z, diff.PrismRewardBalls);
                else if (roll < 80) SpawnNumberedLaneWall(z, diff, 2);
                else SpawnExplosiveWallWave(z, diff);
            }
            else if (zone == 1)
            {
                if (roll < 22) SpawnSingleGlassWithSidePrism(z, diff.PrismRewardBalls);
                else if (roll < 48) SpawnNumberedLaneWall(z, diff, 2);
                else if (roll < 70) SpawnMovingGateWave(z, diff, false);
                else if (roll < 88) SpawnExplosiveWallWave(z, diff);
                else SpawnRotatingFanWave(z, diff);
            }
            else if (zone == 2)
            {
                if (roll < 25) SpawnNumberedLaneWall(z, diff, 3);
                else if (roll < 48) SpawnMovingGateWave(z, diff, true);
                else if (roll < 68) SpawnObsidianSplitWave(z, diff);
                else if (roll < 84) SpawnExplosiveWallWave(z, diff);
                else SpawnRotatingFanWave(z, diff);
            }
            else if (zone == 3)
            {
                if (roll < 26) SpawnNumberedLaneWall(z, diff, 3);
                else if (roll < 50) SpawnMovingGateWave(z, diff, true);
                else if (roll < 72) SpawnObsidianSplitWave(z, diff);
                else if (roll < 88) SpawnRotatingFanWave(z, diff);
                else SpawnExplosiveWallWave(z, diff);
            }
            else
            {
                if (roll < 30) SpawnNumberedLaneWall(z, diff, 3);
                else if (roll < 56) SpawnMovingGateWave(z, diff, true);
                else if (roll < 78) SpawnObsidianSplitWave(z, diff);
                else SpawnRotatingFanWave(z, diff);
            }
        }

        private void SpawnPrismAt(Vector3 pos, int baseBallReward)
        {
            if (NextFloat() < _goldenPrismChance)
            {
                SpawnObstacle(ObstacleKind.GoldenPrism, pos, new Vector3(0.74f, 0.85f, 0.74f), 1, 6,
                    false, default(Vector3), 0f, 0f, 0f, PowerUpKind.None, 0f, 3);
            }
            else
            {
                SpawnObstacle(ObstacleKind.CrystalPrism, pos, new Vector3(0.65f, 0.75f, 0.65f), 1, baseBallReward,
                    false, default(Vector3), 0f, 0f, 0f, PowerUpKind.None, 0f, 1);
            }
        }

        private void SpawnTwinPrisms(float z, int ballReward)
        {
            float spread = NextRange(1.2f, 2.2f);
            float y = NextRange(-0.4f, 0.8f);
            SpawnPrismAt(new Vector3(-spread, y, z), ballReward);
            SpawnPrismAt(new Vector3(spread, y, z), ballReward);
        }

        private void SpawnSingleGlassWithSidePrism(float z, int ballReward)
        {
            SpawnObstacle(ObstacleKind.GlassPane, new Vector3(0f, 0.1f, z), new Vector3(2.3f, 3.6f, 0.35f), 1, 0);
            float side = NextFloat() > 0.5f ? 2.15f : -2.15f;
            SpawnPrismAt(new Vector3(side, NextRange(-0.3f, 0.7f), z - 1.4f), ballReward);
        }

        private void SpawnNumberedLaneWall(float z, DifficultySnapshot diff, int blockCount)
        {
            if (blockCount == 2)
            {
                int centerHp = NextRangeInt(diff.MinBlockHp, diff.MaxBlockHp + 1);
                SpawnObstacle(ObstacleKind.NumberedBlock, new Vector3(0f, 0.1f, z), new Vector3(2.15f, 2.6f, 0.65f), centerHp, 0);
                float prismX = NextFloat() > 0.5f ? -2.25f : 2.25f;
                SpawnPrismAt(new Vector3(prismX, 0.25f, z - 0.8f), diff.PrismRewardBalls);
            }
            else
            {
                int centerHp = NextRangeInt(diff.MinBlockHp, diff.MaxBlockHp + 1);
                int leftHp = Mathf.Max(1, centerHp - NextRangeInt(0, 2));
                int rightHp = centerHp + NextRangeInt(1, 3);

                SpawnObstacle(ObstacleKind.NumberedBlock, new Vector3(0f, 0.15f, z), new Vector3(1.9f, 2.7f, 0.68f), centerHp, 0);
                SpawnObstacle(ObstacleKind.NumberedBlock, new Vector3(-2.15f, 0.15f, z), new Vector3(1.65f, 2.5f, 0.62f), leftHp, 0);
                SpawnObstacle(ObstacleKind.NumberedBlock, new Vector3(2.15f, 0.15f, z), new Vector3(1.65f, 2.5f, 0.62f), rightHp, 0);

                if (diff.ZoneIndex < 4 || NextFloat() < 0.6f)
                {
                    SpawnPrismAt(new Vector3(NextRange(-1.8f, 1.8f), 1.65f, z - 2.6f), diff.PrismRewardBalls);
                }
            }
        }

        private void SpawnExplosiveWallWave(float z, DifficultySnapshot diff)
        {
            int hp = NextRangeInt(diff.MinBlockHp + 1, diff.MaxBlockHp + 3);
            SpawnObstacle(ObstacleKind.NumberedBlock, new Vector3(0f, 0.15f, z), new Vector3(1.85f, 2.55f, 0.65f), hp, 0);
            SpawnObstacle(ObstacleKind.NumberedBlock, new Vector3(-2.1f, 0.15f, z), new Vector3(1.55f, 2.4f, 0.62f), hp + 1, 0);
            SpawnObstacle(ObstacleKind.ExplosiveCube, new Vector3(1.85f, 0.25f, z - 0.45f), new Vector3(1.05f, 1.05f, 1.05f), 1, 0);
            SpawnPrismAt(new Vector3(-2.1f, 1.65f, z - 2.4f), diff.PrismRewardBalls);
        }

        private void SpawnRotatingFanWave(float z, DifficultySnapshot diff)
        {
            float rotSpeed = (NextFloat() > 0.5f ? 1f : -1f) * (58f + diff.ZoneIndex * 14f);
            int hp = diff.ZoneIndex >= 2 ? NextRangeInt(2, 5) : 1;
            SpawnObstacle(ObstacleKind.RotatingBarrier, new Vector3(0f, 0.2f, z), new Vector3(4.5f, 0.72f, 0.42f), hp, 0,
                false, default(Vector3), 0f, 0f, NextRange(0f, 6f), PowerUpKind.None, rotSpeed);
            SpawnPrismAt(new Vector3(NextFloat() > 0.5f ? -2.1f : 2.1f, 0.9f, z - 2.2f), diff.PrismRewardBalls);
        }

        private void SpawnMovingGateWave(float z, DifficultySnapshot diff, bool numbered)
        {
            int hp = numbered ? NextRangeInt(diff.MinBlockHp, Mathf.Max(diff.MinBlockHp + 1, diff.MaxBlockHp - 1)) : 1;
            float phase = NextRange(0f, Mathf.PI * 2f);
            SpawnObstacle(
                ObstacleKind.MovingGate,
                new Vector3(0f, 0.1f, z),
                new Vector3(2.1f, 2.9f, 0.5f),
                hp,
                0,
                true,
                Vector3.right,
                1.45f,
                diff.MovingGateSpeed,
                phase
            );

            if (NextFloat() < (diff.ZoneIndex >= 4 ? 0.5f : 0.85f))
            {
                float px = NextFloat() > 0.5f ? -2.1f : 2.1f;
                SpawnPrismAt(new Vector3(px, -0.2f, z + 2.4f), diff.PrismRewardBalls);
            }
        }

        private void SpawnObsidianSplitWave(float z, DifficultySnapshot diff)
        {
            bool centerIsNumbered = NextFloat() > 0.35f;
            int centerHp = centerIsNumbered ? NextRangeInt(diff.MinBlockHp, diff.MaxBlockHp + 1) : 1;
            ObstacleKind centerKind = centerIsNumbered ? ObstacleKind.NumberedBlock : ObstacleKind.GlassPane;

            SpawnObstacle(centerKind, new Vector3(0f, 0.1f, z), new Vector3(2.15f, 3.1f, 0.6f), centerHp, 0);
            SpawnObstacle(ObstacleKind.ObsidianPillar, new Vector3(-2.3f, 0f, z), new Vector3(1.25f, 4.6f, 0.9f), 999, 0);
            SpawnObstacle(ObstacleKind.ObsidianPillar, new Vector3(2.3f, 0f, z), new Vector3(1.25f, 4.6f, 0.9f), 999, 0);

            if (diff.ZoneIndex < 4 || NextFloat() < 0.55f)
            {
                SpawnPrismAt(new Vector3(0f, 1.55f, z - 3.2f), diff.PrismRewardBalls);
            }
        }

        private void SpawnObstacle(
            ObstacleKind kind,
            Vector3 pos,
            Vector3 size,
            int hp,
            int ballReward,
            bool isMoving = false,
            Vector3 moveAxis = default(Vector3),
            float moveAmp = 0f,
            float moveSpeed = 0f,
            float movePhase = 0f,
            PowerUpKind powerUp = PowerUpKind.None,
            float rotSpeedZ = 0f,
            int shardReward = 1)
        {
            ObstacleEntity ent = _obstaclePool.Get();
            ent.Setup(kind, pos, size, hp, ballReward, _currentPalette, isMoving, moveAxis, moveAmp, moveSpeed, movePhase, powerUp, rotSpeedZ, shardReward, false);
            ActiveObstacles.Add(ent);
        }
    }
}
