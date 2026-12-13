using UnityEngine;

namespace ShatterSurge
{
    public class ObstacleEntity : MonoBehaviour
    {
        public ObstacleKind Kind { get; private set; }
        public PowerUpKind GrantedPowerUp { get; private set; }
        public int CurrentHp { get; private set; }
        public int MaxHp { get; private set; }
        public bool IsBroken { get; private set; }
        public bool PlayerPassed { get; set; }
        public bool ManagedByBoss { get; set; }
        public int BallReward { get; private set; }
        public int ShardReward { get; private set; }
        public bool IsMoving { get; private set; }

        public Vector3 HalfExtents { get; private set; }
        public float HitRadius { get; private set; }

        private Vector3 _baseCenter;
        private Vector3 _moveAxis;
        private float _moveAmplitude;
        private float _moveSpeed;
        private float _movePhase;
        private float _rotSpeedZ;
        private float _currentAngleZ;
        private float _punchTimer;
        private Vector3 _baseScale;

        private MeshFilter _meshFilter;
        private MeshRenderer _meshRenderer;
        private Material _instanceMat;
        private TextMesh _hpLabel;
        private GameObject _hpLabelObj;
        private ZonePalette _palette;

        public void EnsureComponents()
        {
            if (_meshFilter != null) return;

            _meshFilter = gameObject.AddComponent<MeshFilter>();
            _meshRenderer = gameObject.AddComponent<MeshRenderer>();
            _meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _meshRenderer.receiveShadows = false;
            _instanceMat = new Material(MaterialFactory.GetLitShader());
            _meshRenderer.sharedMaterial = _instanceMat;

            _hpLabelObj = new GameObject("HpLabel");
            _hpLabelObj.transform.SetParent(transform, false);
            _hpLabel = _hpLabelObj.AddComponent<TextMesh>();
            _hpLabel.alignment = TextAlignment.Center;
            _hpLabel.anchor = TextAnchor.MiddleCenter;
            _hpLabel.fontSize = 64;
            _hpLabel.characterSize = 0.11f;
            _hpLabel.fontStyle = FontStyle.Bold;
            _hpLabel.color = Color.white;
            Font f = MaterialFactory.GetDefaultFont();
            if (f != null)
            {
                _hpLabel.font = f;
                MeshRenderer tr = _hpLabelObj.GetComponent<MeshRenderer>();
                if (tr != null && f.material != null)
                {
                    tr.sharedMaterial = f.material;
                }
            }
            _hpLabelObj.SetActive(false);
        }

        public void Setup(
            ObstacleKind kind,
            Vector3 center,
            Vector3 size,
            int hp,
            int ballReward,
            ZonePalette palette,
            bool isMoving = false,
            Vector3 moveAxis = default(Vector3),
            float moveAmplitude = 0f,
            float moveSpeed = 0f,
            float movePhase = 0f,
            PowerUpKind powerUp = PowerUpKind.None,
            float rotSpeedZ = 0f,
            int shardReward = 1,
            bool managedByBoss = false)
        {
            EnsureComponents();

            Kind = kind;
            GrantedPowerUp = powerUp;
            _baseCenter = center;
            _palette = palette;
            CurrentHp = Mathf.Max(1, hp);
            MaxHp = CurrentHp;
            BallReward = ballReward;
            ShardReward = shardReward;
            ManagedByBoss = managedByBoss;
            IsBroken = false;
            PlayerPassed = false;
            _punchTimer = 0f;

            IsMoving = isMoving;
            _moveAxis = moveAxis.sqrMagnitude > 0.001f ? moveAxis.normalized : Vector3.right;
            _moveAmplitude = moveAmplitude;
            _moveSpeed = moveSpeed;
            _movePhase = movePhase;
            _rotSpeedZ = rotSpeedZ;
            _currentAngleZ = movePhase * 30f;

            transform.position = center;
            transform.rotation = _rotSpeedZ != 0f ? Quaternion.Euler(0f, 0f, _currentAngleZ) : Quaternion.identity;

            if (kind == ObstacleKind.CrystalPrism || kind == ObstacleKind.PowerUpOrb)
            {
                _meshFilter.sharedMesh = MeshFactory.GetOctahedronMesh();
                _baseScale = size;
                transform.localScale = _baseScale;
                HalfExtents = new Vector3(size.x * 0.58f, size.y * 0.85f, size.z * 0.58f);
                HitRadius = Mathf.Max(HalfExtents.x, HalfExtents.y) * 0.85f;
                _hpLabelObj.SetActive(false);

                Color c = kind == ObstacleKind.CrystalPrism
                    ? palette.AccentGlowColor
                    : GetPowerUpColor(powerUp);
                MaterialFactory.ConfigureTransparent(_instanceMat, new Color(c.r, c.g, c.b, 0.88f), 0.95f, c * 0.85f);
            }
            else if (kind == ObstacleKind.GoldenPrism)
            {
                _meshFilter.sharedMesh = MeshFactory.GetDiamondMesh();
                _baseScale = size;
                transform.localScale = _baseScale;
                HalfExtents = new Vector3(size.x * 0.65f, size.y * 0.90f, size.z * 0.65f);
                HitRadius = Mathf.Max(HalfExtents.x, HalfExtents.y) * 0.9f;
                _hpLabelObj.SetActive(false);

                Color gold = new Color(1.0f, 0.82f, 0.18f, 0.95f);
                MaterialFactory.ConfigureTransparent(_instanceMat, gold, 0.98f, new Color(1f, 0.68f, 0.10f, 1f) * 1.1f);
            }
            else if (kind == ObstacleKind.BossCore)
            {
                _meshFilter.sharedMesh = MeshFactory.GetDiamondMesh();
                _baseScale = size;
                transform.localScale = _baseScale;
                HalfExtents = new Vector3(size.x * 0.65f, size.y * 0.85f, size.z * 0.65f);
                HitRadius = Mathf.Max(HalfExtents.x, HalfExtents.y) * 0.82f;
                _hpLabelObj.SetActive(true);
                UpdateNumberedVisual();
            }
            else if (kind == ObstacleKind.ExplosiveCube)
            {
                _meshFilter.sharedMesh = MeshFactory.GetCubeMesh();
                _baseScale = size;
                transform.localScale = _baseScale;
                HalfExtents = size * 0.5f;
                HitRadius = 0f;
                _hpLabelObj.SetActive(true);
                _hpLabel.text = "✦";
                _hpLabelObj.transform.localScale = new Vector3(0.45f, 0.45f, 1f);
                _hpLabelObj.transform.localPosition = new Vector3(0f, 0f, -0.52f);

                Color blastCol = new Color(1.0f, 0.42f, 0.10f, 0.92f);
                MaterialFactory.ConfigureOpaque(_instanceMat, blastCol, 0.4f, 0.9f, new Color(1f, 0.30f, 0.05f, 1f) * 0.95f);
            }
            else if (kind == ObstacleKind.ObsidianPillar)
            {
                _meshFilter.sharedMesh = MeshFactory.GetCubeMesh();
                _baseScale = size;
                transform.localScale = _baseScale;
                HalfExtents = size * 0.5f;
                HitRadius = 0f;
                _hpLabelObj.SetActive(false);

                Color dark = new Color(0.08f, 0.09f, 0.12f, 1f);
                Color warn = new Color(0.75f, 0.14f, 0.16f, 1f);
                MaterialFactory.ConfigureOpaque(_instanceMat, dark, 0.85f, 0.72f, warn * 0.30f);
            }
            else
            {
                _meshFilter.sharedMesh = MeshFactory.GetCubeMesh();
                _baseScale = size;
                transform.localScale = _baseScale;
                HalfExtents = size * 0.5f;
                HitRadius = 0f;

                bool showNumbers = kind == ObstacleKind.NumberedBlock
                    || kind == ObstacleKind.BossShield
                    || ((kind == ObstacleKind.MovingGate || kind == ObstacleKind.RotatingBarrier) && hp > 1);

                if (showNumbers)
                {
                    _hpLabelObj.SetActive(true);
                    UpdateNumberedVisual();
                }
                else
                {
                    _hpLabelObj.SetActive(false);
                    MaterialFactory.ConfigureTransparent(_instanceMat, palette.GlassTint, 0.95f, palette.AccentGlowColor * 0.22f);
                }
            }
        }

        public void SetWorldPosition(Vector3 pos)
        {
            _baseCenter = pos;
            transform.position = pos;
        }

        public void Step(float elapsedTime, float dt)
        {
            if (IsBroken) return;

            if (!ManagedByBoss)
            {
                Vector3 pos = _baseCenter;
                if (IsMoving)
                {
                    float offset = Mathf.Sin(elapsedTime * _moveSpeed + _movePhase) * _moveAmplitude;
                    pos += _moveAxis * offset;
                }
                transform.position = pos;
            }

            if (Kind == ObstacleKind.CrystalPrism || Kind == ObstacleKind.PowerUpOrb || Kind == ObstacleKind.GoldenPrism || Kind == ObstacleKind.BossCore)
            {
                float spin = Kind == ObstacleKind.GoldenPrism ? 150f : (Kind == ObstacleKind.BossCore ? 65f : 105f);
                transform.Rotate(0f, spin * dt, 22f * dt, Space.Self);
            }
            else if (Kind == ObstacleKind.RotatingBarrier && _rotSpeedZ != 0f)
            {
                _currentAngleZ += _rotSpeedZ * dt;
                transform.rotation = Quaternion.Euler(0f, 0f, _currentAngleZ);
            }
            else if (Kind == ObstacleKind.ExplosiveCube)
            {
                float pulse = 1f + Mathf.Sin(elapsedTime * 7f) * 0.06f;
                transform.localScale = _baseScale * pulse;
                return;
            }

            if (_punchTimer > 0f)
            {
                _punchTimer = Mathf.Max(0f, _punchTimer - dt);
                float p = Mathf.Sin((_punchTimer / 0.12f) * Mathf.PI) * 0.12f;
                transform.localScale = _baseScale * (1f + p);
            }
            else
            {
                transform.localScale = _baseScale;
            }
        }

        public bool TakeDamage(int damage, bool piercing, out bool shatteredNow)
        {
            shatteredNow = false;
            if (IsBroken) return false;

            if (Kind == ObstacleKind.ObsidianPillar)
            {
                _punchTimer = 0.08f;
                return false;
            }

            bool isFragile = Kind == ObstacleKind.CrystalPrism
                          || Kind == ObstacleKind.GoldenPrism
                          || Kind == ObstacleKind.PowerUpOrb
                          || Kind == ObstacleKind.GlassPane
                          || Kind == ObstacleKind.ExplosiveCube;

            if ((piercing && Kind != ObstacleKind.BossCore && Kind != ObstacleKind.BossShield) || isFragile)
            {
                CurrentHp = 0;
                IsBroken = true;
                shatteredNow = true;
                return true;
            }

            CurrentHp -= Mathf.Max(1, damage);
            if (CurrentHp <= 0)
            {
                CurrentHp = 0;
                IsBroken = true;
                shatteredNow = true;
                return true;
            }

            _punchTimer = 0.12f;
            UpdateNumberedVisual();
            return true;
        }

        public Color GetShardColor()
        {
            if (Kind == ObstacleKind.CrystalPrism) return _palette != null ? _palette.AccentGlowColor : Color.cyan;
            if (Kind == ObstacleKind.GoldenPrism) return new Color(1.0f, 0.82f, 0.22f, 1f);
            if (Kind == ObstacleKind.ExplosiveCube) return new Color(1.0f, 0.45f, 0.12f, 1f);
            if (Kind == ObstacleKind.BossCore) return new Color(1.0f, 0.22f, 0.48f, 1f);
            if (Kind == ObstacleKind.BossShield) return new Color(0.95f, 0.55f, 0.22f, 1f);
            if (Kind == ObstacleKind.PowerUpOrb) return GetPowerUpColor(GrantedPowerUp);
            if (Kind == ObstacleKind.NumberedBlock || MaxHp > 1)
            {
                float t = Mathf.Clamp01((float)CurrentHp / Mathf.Max(1, MaxHp));
                return _palette != null
                    ? Color.Lerp(_palette.BlockLowHpColor, _palette.BlockHighHpColor, t)
                    : Color.Lerp(Color.cyan, Color.red, t);
            }
            return _palette != null ? _palette.GlassTint : new Color(0.7f, 0.95f, 1f, 1f);
        }

        public bool CheckPlayerCollision(Vector3 playerPos, float playerRadius)
        {
            if (IsBroken || PlayerPassed) return false;
            if (Kind == ObstacleKind.CrystalPrism || Kind == ObstacleKind.GoldenPrism || Kind == ObstacleKind.PowerUpOrb) return false;

            Vector3 diff = playerPos - transform.position;
            if (Kind == ObstacleKind.RotatingBarrier)
            {
                diff = Quaternion.Inverse(transform.rotation) * diff;
            }

            Vector3 ext = HalfExtents;
            bool overlapX = Mathf.Abs(diff.x) <= (ext.x + playerRadius);
            bool overlapY = Mathf.Abs(diff.y) <= (ext.y + playerRadius);
            bool overlapZ = Mathf.Abs(diff.z) <= (ext.z + playerRadius);

            return overlapX && overlapY && overlapZ;
        }

        public bool IntersectSegment(Vector3 p0, Vector3 p1, float ballRadius, out Vector3 hitPoint, out Vector3 hitNormal)
        {
            hitPoint = p1;
            hitNormal = -Vector3.forward;

            if (IsBroken) return false;

            Vector3 c = transform.position;

            if (HitRadius > 0f)
            {
                return IntersectSegmentSphere(p0, p1, c, HitRadius + ballRadius, out hitPoint, out hitNormal);
            }

            if (Kind == ObstacleKind.RotatingBarrier)
            {
                Quaternion rot = transform.rotation;
                Quaternion inv = Quaternion.Inverse(rot);
                Vector3 lp0 = inv * (p0 - c);
                Vector3 lp1 = inv * (p1 - c);
                Vector3 expanded = HalfExtents + new Vector3(ballRadius, ballRadius, ballRadius);
                if (IntersectSegmentAabb(lp0, lp1, -expanded, expanded, out Vector3 lHit, out Vector3 lNorm))
                {
                    hitPoint = c + (rot * lHit);
                    hitNormal = (rot * lNorm).normalized;
                    return true;
                }
                return false;
            }

            Vector3 boxExpanded = HalfExtents + new Vector3(ballRadius, ballRadius, ballRadius);
            return IntersectSegmentAabb(p0, p1, c - boxExpanded, c + boxExpanded, out hitPoint, out hitNormal);
        }

        private void UpdateNumberedVisual()
        {
            if (_hpLabel != null)
            {
                _hpLabel.text = CurrentHp.ToString();
                float sx = Mathf.Max(0.25f, _baseScale.x);
                float sy = Mathf.Max(0.25f, _baseScale.y);
                float sz = Mathf.Max(0.15f, _baseScale.z);
                float fontWorld = Mathf.Min(sx, sy) * 0.45f;
                _hpLabelObj.transform.localScale = new Vector3(fontWorld / sx, fontWorld / sy, 1f / sz);
                _hpLabelObj.transform.localPosition = new Vector3(0f, 0f, Kind == ObstacleKind.BossCore ? -0.70f : -0.52f);
            }

            if (Kind == ObstacleKind.BossCore)
            {
                float ratio = Mathf.Clamp01((float)CurrentHp / Mathf.Max(1, MaxHp));
                Color c = Color.Lerp(new Color(1f, 0.20f, 0.35f, 0.95f), new Color(0.85f, 0.18f, 0.95f, 0.95f), ratio);
                MaterialFactory.ConfigureTransparent(_instanceMat, c, 0.96f, c * 0.85f);
                return;
            }

            if (Kind == ObstacleKind.BossShield)
            {
                Color c = new Color(1.0f, 0.56f, 0.18f, 0.88f);
                MaterialFactory.ConfigureTransparent(_instanceMat, c, 0.92f, c * 0.55f);
                return;
            }

            float hpRatio = Mathf.Clamp01((CurrentHp - 1f) / 10f);
            Color low = _palette != null ? _palette.BlockLowHpColor : new Color(0.2f, 0.85f, 0.95f, 0.78f);
            Color high = _palette != null ? _palette.BlockHighHpColor : new Color(0.95f, 0.25f, 0.30f, 0.86f);
            Color tint = Color.Lerp(low, high, hpRatio);
            MaterialFactory.ConfigureTransparent(_instanceMat, tint, 0.92f, tint * 0.35f);
        }

        private static Color GetPowerUpColor(PowerUpKind kind)
        {
            switch (kind)
            {
                case PowerUpKind.Piercing: return new Color(0.25f, 1.0f, 0.48f, 1f);
                case PowerUpKind.SlowMo: return new Color(0.35f, 0.78f, 1.0f, 1f);
                case PowerUpKind.MegaBall: return new Color(1.0f, 0.76f, 0.18f, 1f);
                case PowerUpKind.SplitShot: return new Color(0.96f, 0.38f, 1.0f, 1f);
                default: return Color.white;
            }
        }

        private static bool IntersectSegmentSphere(Vector3 p0, Vector3 p1, Vector3 center, float radius, out Vector3 hitPoint, out Vector3 hitNormal)
        {
            hitPoint = p1;
            hitNormal = -Vector3.forward;

            Vector3 d = p1 - p0;
            float lenSq = d.sqrMagnitude;
            if (lenSq < 1e-6f)
            {
                if ((p0 - center).sqrMagnitude <= radius * radius)
                {
                    hitPoint = p0;
                    hitNormal = (p0 - center).normalized;
                    if (hitNormal.sqrMagnitude < 0.001f) hitNormal = -Vector3.forward;
                    return true;
                }
                return false;
            }

            float t = Mathf.Clamp01(Vector3.Dot(center - p0, d) / lenSq);
            Vector3 closest = p0 + d * t;
            Vector3 diff = closest - center;
            if (diff.sqrMagnitude <= radius * radius)
            {
                hitPoint = closest;
                hitNormal = diff.sqrMagnitude > 1e-5f ? diff.normalized : -d.normalized;
                return true;
            }
            return false;
        }

        private static bool IntersectSegmentAabb(Vector3 p0, Vector3 p1, Vector3 min, Vector3 max, out Vector3 hitPoint, out Vector3 hitNormal)
        {
            hitPoint = p1;
            hitNormal = -Vector3.forward;

            Vector3 d = p1 - p0;
            float tMin = 0f;
            float tMax = 1f;
            Vector3 normal = -Vector3.forward;

            for (int axis = 0; axis < 3; axis++)
            {
                float origin = p0[axis];
                float dir = d[axis];
                float bMin = min[axis];
                float bMax = max[axis];

                if (Mathf.Abs(dir) < 1e-6f)
                {
                    if (origin < bMin || origin > bMax) return false;
                }
                else
                {
                    float inv = 1f / dir;
                    float t1 = (bMin - origin) * inv;
                    float t2 = (bMax - origin) * inv;
                    float sign = -1f;
                    if (t1 > t2)
                    {
                        float tmp = t1;
                        t1 = t2;
                        t2 = tmp;
                        sign = 1f;
                    }

                    if (t1 > tMin)
                    {
                        tMin = t1;
                        normal = Vector3.zero;
                        normal[axis] = sign;
                    }
                    if (t2 < tMax)
                    {
                        tMax = t2;
                    }
                    if (tMin > tMax) return false;
                }
            }

            hitPoint = p0 + d * tMin;
            hitNormal = normal;
            return true;
        }
    }
}
