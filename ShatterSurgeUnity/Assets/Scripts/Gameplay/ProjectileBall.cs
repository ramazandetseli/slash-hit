using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShatterSurge
{
    public class ProjectileBall : MonoBehaviour
    {
        private Vector3 _velocity;
        private float _radius;
        private int _damage;
        private bool _piercing;
        private bool _isCritical;
        private bool _isSplitEnabled;
        private bool _hasSplit;
        private bool _isRainbow;
        private int _bouncesLeft;
        private float _age;
        private float _maxLife = 4.2f;

        private MeshRenderer _renderer;
        private Material _material;
        private TrailRenderer _trail;
        private Material _trailMat;

        private Action<ProjectileBall, ObstacleEntity, Vector3, Vector3> _onHitObstacle;
        private Action<ProjectileBall> _onExpire;

        public int Damage { get { return _damage; } }
        public bool IsPiercing { get { return _piercing; } }
        public bool IsCritical { get { return _isCritical; } }
        public bool CanTriggerSplit { get { return _isSplitEnabled && !_hasSplit; } }
        public Vector3 CurrentVelocity { get { return _velocity; } }

        public void MarkSplitUsed()
        {
            _hasSplit = true;
        }

        public void EnsureVisuals()
        {
            if (_renderer != null) return;

            MeshFilter mf = gameObject.AddComponent<MeshFilter>();
            mf.sharedMesh = MeshFactory.GetSphereMesh();

            _renderer = gameObject.AddComponent<MeshRenderer>();
            _renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _renderer.receiveShadows = false;
            _material = MaterialFactory.CreateOpaque(null, Color.white, 0.92f, 0.92f, Color.cyan * 0.4f);
            _renderer.sharedMaterial = _material;

            _trail = gameObject.AddComponent<TrailRenderer>();
            _trail.time = 0.22f;
            _trail.startWidth = 0.24f;
            _trail.endWidth = 0.02f;
            _trail.minVertexDistance = 0.15f;
            _trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _trail.receiveShadows = false;
            _trailMat = MaterialFactory.CreateTrailMaterial(new Color(0.55f, 0.88f, 1f, 0.8f));
            _trail.sharedMaterial = _trailMat;
        }

        public void Launch(
            Vector3 origin,
            Vector3 velocity,
            SkinDefinition skin,
            bool piercing,
            bool megaBall,
            bool isCritical,
            bool splitShot,
            bool isFever,
            bool isMiniSplitChild,
            Action<ProjectileBall, ObstacleEntity, Vector3, Vector3> onHitObstacle,
            Action<ProjectileBall> onExpire)
        {
            EnsureVisuals();

            transform.position = origin;
            _velocity = velocity;
            _piercing = piercing || isFever;
            _isCritical = isCritical;
            _isSplitEnabled = splitShot && !isMiniSplitChild;
            _hasSplit = isMiniSplitChild;
            _isRainbow = skin.IsAnimatedRainbow;

            int baseDmg = megaBall ? 3 : 1;
            if (isFever) baseDmg = Mathf.Max(baseDmg, 2);
            _damage = isCritical ? baseDmg * 2 : baseDmg;

            _radius = megaBall ? 0.34f : (isMiniSplitChild ? 0.16f : (isCritical ? 0.26f : 0.22f));
            _bouncesLeft = isMiniSplitChild ? 1 : 2;
            _age = 0f;

            float scale = _radius * 2f;
            transform.localScale = new Vector3(scale, scale, scale);

            Color primary = skin.PrimaryColor;
            Color emissive = skin.EmissiveColor;
            Color trailCol = skin.TrailColor;

            if (isFever)
            {
                primary = new Color(0.35f, 1.0f, 0.95f, 1f);
                emissive = new Color(1.0f, 0.82f, 0.22f, 1f);
                trailCol = new Color(0.35f, 1.0f, 0.92f, 0.92f);
            }
            else if (isCritical)
            {
                primary = new Color(1.0f, 0.90f, 0.30f, 1f);
                emissive = new Color(1.0f, 0.48f, 0.10f, 1f);
                trailCol = new Color(1.0f, 0.85f, 0.25f, 0.92f);
            }
            else if (megaBall)
            {
                primary = new Color(1.0f, 0.82f, 0.24f, 1f);
                emissive = new Color(1.0f, 0.55f, 0.10f, 1f);
                trailCol = new Color(1.0f, 0.72f, 0.20f, 0.9f);
            }
            else if (_piercing)
            {
                primary = new Color(0.35f, 1.0f, 0.62f, 1f);
                emissive = new Color(0.20f, 0.95f, 0.48f, 1f);
                trailCol = new Color(0.35f, 1.0f, 0.65f, 0.9f);
            }

            MaterialFactory.SetBaseColor(_material, primary);
            MaterialFactory.ApplyEmission(_material, emissive * 0.75f);

            if (_trailMat != null)
            {
                MaterialFactory.SetBaseColor(_trailMat, trailCol);
            }
            _trail.startWidth = scale * 0.72f;
            _trail.Clear();

            _onHitObstacle = onHitObstacle;
            _onExpire = onExpire;
        }

        public bool Step(float dt, float cameraZ, List<ObstacleEntity> obstacles)
        {
            _age += dt;
            if (_age >= _maxLife)
            {
                Expire();
                return false;
            }

            if (_isRainbow && !_isCritical)
            {
                float hue = (Time.unscaledTime * 0.9f + _age * 1.4f) % 1.0f;
                Color c = Color.HSVToRGB(hue, 0.85f, 1.0f);
                MaterialFactory.SetBaseColor(_material, c);
                MaterialFactory.ApplyEmission(_material, c * 0.8f);
                if (_trailMat != null) MaterialFactory.SetBaseColor(_trailMat, c);
            }

            Vector3 prevPos = transform.position;
            _velocity.y -= 8.8f * dt;
            Vector3 nextPos = prevPos + _velocity * dt;

            float wallX = GameConfig.CorridorHalfWidth + 0.55f - _radius;
            float wallY = GameConfig.CorridorHalfHeight + 0.45f - _radius;
            if (nextPos.x < -wallX)
            {
                nextPos.x = -wallX;
                _velocity.x = Mathf.Abs(_velocity.x) * 0.78f;
            }
            else if (nextPos.x > wallX)
            {
                nextPos.x = wallX;
                _velocity.x = -Mathf.Abs(_velocity.x) * 0.78f;
            }

            if (nextPos.y < -wallY)
            {
                nextPos.y = -wallY;
                _velocity.y = Mathf.Abs(_velocity.y) * 0.72f;
            }
            else if (nextPos.y > wallY)
            {
                nextPos.y = wallY;
                _velocity.y = -Mathf.Abs(_velocity.y) * 0.72f;
            }

            ObstacleEntity closestHit = null;
            float closestDistSq = float.MaxValue;
            Vector3 bestPoint = nextPos;
            Vector3 bestNormal = -Vector3.forward;

            for (int i = 0; i < obstacles.Count; i++)
            {
                ObstacleEntity obs = obstacles[i];
                if (obs == null || obs.IsBroken) continue;

                float zDiff = Mathf.Abs(obs.transform.position.z - nextPos.z);
                if (zDiff > 8.5f) continue;

                if (obs.IntersectSegment(prevPos, nextPos, _radius, out Vector3 hp, out Vector3 hn))
                {
                    float dSq = (hp - prevPos).sqrMagnitude;
                    if (dSq < closestDistSq)
                    {
                        closestDistSq = dSq;
                        closestHit = obs;
                        bestPoint = hp;
                        bestNormal = hn;
                    }
                }
            }

            if (closestHit != null)
            {
                bool isBossObject = closestHit.Kind == ObstacleKind.BossCore || closestHit.Kind == ObstacleKind.BossShield;
                bool shouldBounce = true;
                if (_piercing && closestHit.Kind != ObstacleKind.ObsidianPillar && !isBossObject)
                {
                    shouldBounce = false;
                }

                if (_onHitObstacle != null)
                {
                    _onHitObstacle(this, closestHit, bestPoint, bestNormal);
                }

                if (!shouldBounce)
                {
                    transform.position = nextPos;
                    return true;
                }

                if (closestHit.IsBroken && closestHit.Kind != ObstacleKind.NumberedBlock && !isBossObject)
                {
                    transform.position = bestPoint + _velocity.normalized * 0.08f;
                    _velocity *= 0.88f;
                    return true;
                }

                if (_bouncesLeft > 0)
                {
                    _bouncesLeft--;
                    _velocity = Vector3.Reflect(_velocity, bestNormal) * 0.74f;
                    transform.position = bestPoint + bestNormal * 0.06f;
                    return true;
                }

                Expire();
                return false;
            }

            transform.position = nextPos;

            if (nextPos.z < cameraZ - 4f || nextPos.z > cameraZ + 96f)
            {
                Expire();
                return false;
            }

            return true;
        }

        private void Expire()
        {
            if (_onExpire != null) _onExpire(this);
        }
    }
}
