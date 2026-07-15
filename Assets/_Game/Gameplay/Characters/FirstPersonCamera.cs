using Chameleon.Gameplay.Roles;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Chameleon.Gameplay.Characters
{
    public sealed class FirstPersonCamera : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private OfflineRoleController _inputSource;
        [SerializeField] private Vector3 _eyeOffset = new Vector3(0f, 1.55f, 0f);
        [SerializeField, Min(0f)] private float _lookSensitivity = 0.12f;
        [SerializeField] private float _minimumPitch = -85f;
        [SerializeField] private float _maximumPitch = 85f;

        private float _pitch;

        public void Configure(Transform target, OfflineRoleController inputSource)
        {
            _target = target;
            _inputSource = inputSource;
        }

        private void OnEnable()
        {
            _pitch = 0f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void LateUpdate()
        {
            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }

            if (_target == null || _inputSource == null)
            {
                return;
            }

            Vector2 look = _inputSource.LookInput;
            _target.Rotate(0f, look.x * _lookSensitivity, 0f, Space.World);
            _pitch = Mathf.Clamp(_pitch - look.y * _lookSensitivity, _minimumPitch, _maximumPitch);
            transform.SetPositionAndRotation(
                _target.position + _target.TransformVector(_eyeOffset),
                Quaternion.Euler(_pitch, _target.eulerAngles.y, 0f));
        }
    }
}
