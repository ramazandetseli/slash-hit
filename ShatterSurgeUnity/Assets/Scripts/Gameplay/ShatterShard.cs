using System;
using UnityEngine;

namespace ShatterSurge
{
    public class ShatterShard : MonoBehaviour
    {
        private Vector3 _velocity;
        private Vector3 _angularVel;
        private Vector3 _startScale;
        private float _age;
        private float _lifetime;
        private MeshRenderer _renderer;
        private Material _material;
        private Action<ShatterShard> _onDone;

        public void EnsureVisuals()
        {
            if (_renderer != null) return;
            MeshFilter mf = gameObject.AddComponent<MeshFilter>();
            mf.sharedMesh = MeshFactory.GetShardMesh();
            _renderer = gameObject.AddComponent<MeshRenderer>();
            _renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _renderer.receiveShadows = false;
            _material = MaterialFactory.CreateOpaque(null, Color.cyan, 0.85f, 0.9f, Color.cyan * 0.4f);
            _renderer.sharedMaterial = _material;
        }

        public void Launch(Vector3 pos, Vector3 vel, Vector3 scale, Color color, float lifetime, Action<ShatterShard> onDone)
        {
            EnsureVisuals();
            transform.position = pos;
            transform.rotation = UnityEngine.Random.rotation;
            _startScale = scale;
            transform.localScale = scale;

            _velocity = vel;
            _angularVel = new Vector3(
                UnityEngine.Random.Range(-520f, 520f),
                UnityEngine.Random.Range(-520f, 520f),
                UnityEngine.Random.Range(-520f, 520f)
            );
            _age = 0f;
            _lifetime = Mathf.Max(0.2f, lifetime);
            _onDone = onDone;

            Color opaque = new Color(color.r, color.g, color.b, 1f);
            MaterialFactory.SetBaseColor(_material, opaque);
            MaterialFactory.ApplyEmission(_material, opaque * 0.45f);
        }

        public bool Step(float dt)
        {
            _age += dt;
            if (_age >= _lifetime)
            {
                if (_onDone != null) _onDone(this);
                return false;
            }

            _velocity.y -= 13.5f * dt;
            transform.position += _velocity * dt;
            transform.Rotate(_angularVel * dt, Space.Self);

            float u = _age / _lifetime;
            float shrink = 1f - (u * u);
            transform.localScale = _startScale * shrink;
            return true;
        }
    }
}
