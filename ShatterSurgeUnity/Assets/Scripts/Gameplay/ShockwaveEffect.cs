using System;
using UnityEngine;

namespace ShatterSurge
{
    public class ShockwaveEffect : MonoBehaviour
    {
        private float _age;
        private float _duration;
        private float _startScale;
        private float _endScale;
        private Color _baseColor;
        private MeshRenderer _renderer;
        private Material _material;
        private Action<ShockwaveEffect> _onDone;

        public void EnsureVisuals()
        {
            if (_renderer != null) return;
            MeshFilter mf = gameObject.AddComponent<MeshFilter>();
            mf.sharedMesh = MeshFactory.GetRingMesh();
            _renderer = gameObject.AddComponent<MeshRenderer>();
            _renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _renderer.receiveShadows = false;
            _material = MaterialFactory.CreateTrailMaterial(Color.cyan);
            _renderer.sharedMaterial = _material;
        }

        public void Play(Vector3 pos, Color color, float startRadius, float endRadius, float duration, Action<ShockwaveEffect> onDone)
        {
            EnsureVisuals();
            transform.position = pos;
            transform.rotation = Quaternion.identity;
            _startScale = startRadius;
            _endScale = endRadius;
            _duration = Mathf.Max(0.15f, duration);
            _age = 0f;
            _baseColor = color;
            _onDone = onDone;

            transform.localScale = new Vector3(_startScale, _startScale, 1f);
            MaterialFactory.SetBaseColor(_material, new Color(color.r, color.g, color.b, 0.9f));
        }

        public bool Step(float dt)
        {
            _age += dt;
            if (_age >= _duration)
            {
                if (_onDone != null) _onDone(this);
                return false;
            }

            float u = _age / _duration;
            float ease = 1f - (1f - u) * (1f - u);
            float scale = Mathf.Lerp(_startScale, _endScale, ease);
            transform.localScale = new Vector3(scale, scale, 1f);

            float alpha = (1f - u) * 0.85f;
            MaterialFactory.SetBaseColor(_material, new Color(_baseColor.r, _baseColor.g, _baseColor.b, alpha));
            return true;
        }
    }
}
