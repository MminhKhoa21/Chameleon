using Chameleon.Gameplay.Roles;
using UnityEngine;

namespace Chameleon.Gameplay.Characters
{
    public sealed class ThirdPersonOrbitCamera : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private OfflineRoleController _inputSource;
        [SerializeField] private Vector3 _pivotOffset = new Vector3(0f, 1.45f, 0f);
        [SerializeField, Min(0.1f)] private float _distance = 5f;
        [SerializeField, Min(0f)] private float _lookSensitivity = 0.12f;
        [SerializeField] private float _minimumPitch = -30f;
        [SerializeField] private float _maximumPitch = 70f;
        [SerializeField, Min(0.01f)] private float _collisionRadius = 0.25f;
        [SerializeField, Min(0f)] private float _collisionPadding = 0.08f;
        [SerializeField] private LayerMask _collisionMask = ~0;

        private float _yaw;
        private float _pitch = 15f;

        public void Configure(Transform target, OfflineRoleController inputSource)
        {
            _target = target;
            _inputSource = inputSource;
        }

        public void SetCollisionMask(LayerMask collisionMask)
        {
            _collisionMask = collisionMask;
        }

        private void OnEnable()
        {
            if (_target != null)
            {
                _yaw = _target.eulerAngles.y;
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void LateUpdate()
        {
            if (UnityEngine.InputSystem.Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }

            if (_target == null || _inputSource == null)
            {
                return;
            }

            Vector2 look = _inputSource.LookInput;
            _yaw += look.x * _lookSensitivity;
            _pitch = Mathf.Clamp(_pitch - look.y * _lookSensitivity, _minimumPitch, _maximumPitch);

            Quaternion orbitRotation = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 pivot = _target.position + _pivotOffset;
            Vector3 backwards = orbitRotation * Vector3.back;
            float resolvedDistance = _distance;
            if (Physics.SphereCast(
                    pivot,
                    _collisionRadius,
                    backwards,
                    out RaycastHit hit,
                    _distance,
                    _collisionMask,
                    QueryTriggerInteraction.Ignore))
            {
                resolvedDistance = Mathf.Max(0.15f, hit.distance - _collisionPadding);
            }

            transform.SetPositionAndRotation(pivot + backwards * resolvedDistance, orbitRotation);
        }
    }
}
