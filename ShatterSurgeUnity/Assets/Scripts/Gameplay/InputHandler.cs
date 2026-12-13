using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

namespace ShatterSurge
{
    public class InputHandler : MonoBehaviour
    {
        private Camera _camera;
        private float _cooldownTimer;
        private readonly List<RaycastResult> _raycastResults = new List<RaycastResult>(8);

        public void Initialize(Camera cam)
        {
            _camera = cam;
        }

        public bool PollShootRay(float dt, float cooldownSeconds, out Ray aimRay, out Vector2 normalizedScreenPos)
        {
            aimRay = default(Ray);
            normalizedScreenPos = new Vector2(0.5f, 0.5f);

            if (_cooldownTimer > 0f)
            {
                _cooldownTimer = Mathf.Max(0f, _cooldownTimer - dt);
            }

            if (_camera == null) _camera = Camera.main;
            if (_camera == null) return false;

            ReadPointerState(out bool pressed, out bool held, out Vector2 screenPos, out int pointerId);

            if (!pressed && !held) return false;
            if (_cooldownTimer > 0f) return false;

            if (IsPointerOverUi(pointerId, screenPos))
            {
                return false;
            }

            _cooldownTimer = Mathf.Max(0.04f, cooldownSeconds);
            aimRay = _camera.ScreenPointToRay(new Vector3(screenPos.x, screenPos.y, 0f));

            float nx = Screen.width > 0 ? Mathf.Clamp01(screenPos.x / Screen.width) : 0.5f;
            float ny = Screen.height > 0 ? Mathf.Clamp01(screenPos.y / Screen.height) : 0.5f;
            normalizedScreenPos = new Vector2(nx, ny);
            return true;
        }

        private void ReadPointerState(out bool pressed, out bool held, out Vector2 screenPos, out int pointerId)
        {
            pressed = false;
            held = false;
            screenPos = Vector2.zero;
            pointerId = -1;

#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            {
                var touch = Touchscreen.current.primaryTouch;
                pressed = touch.press.wasPressedThisFrame;
                held = touch.press.isPressed;
                screenPos = touch.position.ReadValue();
                pointerId = touch.touchId.ReadValue();
                return;
            }
            if (Mouse.current != null)
            {
                pressed = Mouse.current.leftButton.wasPressedThisFrame;
                held = Mouse.current.leftButton.isPressed;
                screenPos = Mouse.current.position.ReadValue();
                pointerId = -1;
            }
#else
            if (Input.touchCount > 0)
            {
                Touch t = Input.GetTouch(0);
                pressed = t.phase == TouchPhase.Began;
                held = t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary;
                screenPos = t.position;
                pointerId = t.fingerId;
                return;
            }

            if (Input.GetMouseButtonDown(0))
            {
                pressed = true;
                held = true;
                Vector3 mp = Input.mousePosition;
                screenPos = new Vector2(mp.x, mp.y);
            }
            else if (Input.GetMouseButton(0))
            {
                held = true;
                Vector3 mp = Input.mousePosition;
                screenPos = new Vector2(mp.x, mp.y);
            }
#endif
        }

        private bool IsPointerOverUi(int pointerId, Vector2 screenPos)
        {
            EventSystem es = EventSystem.current;
            if (es == null) return false;

            if (pointerId >= 0 && es.IsPointerOverGameObject(pointerId)) return true;
            if (es.IsPointerOverGameObject()) return true;

            PointerEventData eventData = new PointerEventData(es);
            eventData.position = screenPos;
            _raycastResults.Clear();
            es.RaycastAll(eventData, _raycastResults);
            return _raycastResults.Count > 0;
        }
    }
}
