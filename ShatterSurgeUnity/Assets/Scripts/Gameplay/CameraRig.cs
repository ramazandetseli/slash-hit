using UnityEngine;

namespace ShatterSurge
{
    public class CameraRig : MonoBehaviour
    {
        public float ForwardZ { get; private set; }
        public Vector3 EyePosition { get { return transform.position; } }

        private Camera _camera;
        private float _shakeIntensity;
        private float _shakeTimer;
        private float _aimSwayX;
        private float _targetFov = 62f;

        public void Initialize(Camera cam)
        {
            _camera = cam;
            if (_camera != null)
            {
                _camera.fieldOfView = 62f;
                _camera.nearClipPlane = 0.25f;
                _camera.farClipPlane = 130f;
            }
        }

        public void ResetToStart()
        {
            ForwardZ = 0f;
            _shakeIntensity = 0f;
            _shakeTimer = 0f;
            _aimSwayX = 0f;
            transform.position = new Vector3(0f, 0.35f, 0f);
            transform.rotation = Quaternion.identity;
            if (_camera != null) _camera.fieldOfView = 62f;
        }

        public void SetStartZ(float z)
        {
            ForwardZ = Mathf.Max(0f, z);
            transform.position = new Vector3(0f, 0.35f, ForwardZ);
            transform.rotation = Quaternion.identity;
        }

        public void AddShake(float intensity, float duration)
        {
            float scale = SaveSystem.ShakeScale;
            if (scale <= 0.01f) return;
            _shakeIntensity = Mathf.Max(_shakeIntensity, intensity * scale);
            _shakeTimer = Mathf.Max(_shakeTimer, duration);
        }

        public void NudgeAimSway(float normalizedX)
        {
            _aimSwayX = Mathf.Clamp(normalizedX * 0.16f, -0.18f, 0.18f);
        }

        public void Step(float forwardSpeed, float dt, float elapsed, bool slowMoActive, bool isPlaying)
        {
            ForwardZ += forwardSpeed * dt;

            float bobY = isPlaying ? Mathf.Sin(elapsed * 2.4f) * 0.04f : Mathf.Sin(elapsed * 1.1f) * 0.025f;
            float bobX = isPlaying ? Mathf.Cos(elapsed * 1.3f) * 0.03f : 0f;

            Vector3 shakeOffset = Vector3.zero;
            if (_shakeTimer > 0f)
            {
                _shakeTimer = Mathf.Max(0f, _shakeTimer - dt);
                float damper = _shakeTimer > 0f ? 1f : 0f;
                shakeOffset = new Vector3(
                    Random.Range(-1f, 1f) * _shakeIntensity * damper,
                    Random.Range(-1f, 1f) * _shakeIntensity * damper,
                    0f
                );
                _shakeIntensity = Mathf.Lerp(_shakeIntensity, 0f, dt * 8f);
            }

            _aimSwayX = Mathf.Lerp(_aimSwayX, 0f, dt * 5f);

            transform.position = new Vector3(_aimSwayX + bobX, 0.35f + bobY, ForwardZ) + shakeOffset;
            transform.rotation = Quaternion.Euler(0f, _aimSwayX * 7f, -_aimSwayX * 5f);

            if (_camera != null)
            {
                float speedFactor = Mathf.Clamp01((forwardSpeed - 11f) / 16f);
                _targetFov = slowMoActive ? 56f : Mathf.Lerp(61f, 71f, speedFactor);
                _camera.fieldOfView = Mathf.Lerp(_camera.fieldOfView, _targetFov, dt * 6f);
            }
        }
    }
}
