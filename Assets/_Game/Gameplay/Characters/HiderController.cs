using UnityEngine;
using UnityEngine.InputSystem;

namespace Chameleon.Gameplay.Characters
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class HiderController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField, Min(0f)] private float _walkSpeed = 4f;
        [SerializeField, Min(0f)] private float _runSpeed = 7f;
        [SerializeField, Min(0f)] private float _rotationSpeed = 14f;
        [SerializeField, Min(0f)] private float _jumpHeight = 1.4f;
        [SerializeField] private float _gravity = -24f;
        [SerializeField, Min(0f)] private float _groundedForce = 2f;
        [SerializeField, Min(0.01f)] private float _groundProbeDistance = 0.15f;
        [SerializeField] private LayerMask _groundMask = ~(1 << 8);
        [SerializeField] private Transform _cameraTransform;

        private CharacterController _characterController;
        private InputAction _moveAction;
        private InputAction _lookAction;
        private InputAction _runAction;
        private InputAction _jumpAction;
        private float _verticalVelocity;
        private bool _faceMovement = true;

        public Vector2 LookInput { get; private set; }
        public bool IsGrounded { get; private set; }
        public float HorizontalSpeed { get; private set; }

        public void SetCamera(Transform cameraTransform)
        {
            _cameraTransform = cameraTransform;
        }

        public void SetFaceMovement(bool faceMovement)
        {
            _faceMovement = faceMovement;
        }

        private void Awake()
        {
            _characterController = GetComponent<CharacterController>();
            CreateInputActions();
        }

        private void OnEnable()
        {
            _moveAction.Enable();
            _lookAction.Enable();
            _runAction.Enable();
            _jumpAction.Enable();
        }

        private void OnDisable()
        {
            _moveAction.Disable();
            _lookAction.Disable();
            _runAction.Disable();
            _jumpAction.Disable();
            LookInput = Vector2.zero;
            HorizontalSpeed = 0f;
            _verticalVelocity = 0f;
        }

        private void OnDestroy()
        {
            _moveAction.Dispose();
            _lookAction.Dispose();
            _runAction.Dispose();
            _jumpAction.Dispose();
        }

        private void Update()
        {
            Vector2 moveInput = _moveAction.ReadValue<Vector2>();
            LookInput = _lookAction.ReadValue<Vector2>();
            IsGrounded = CheckGrounded();

            if (IsGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -_groundedForce;
            }

            if (IsGrounded && _jumpAction.WasPressedThisFrame())
            {
                _verticalVelocity = Mathf.Sqrt(_jumpHeight * -2f * _gravity);
            }

            Transform reference = _cameraTransform != null ? _cameraTransform : transform;
            Vector3 forward = reference.forward;
            Vector3 right = reference.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            Vector3 moveDirection = forward * moveInput.y + right * moveInput.x;
            if (moveDirection.sqrMagnitude > 1f)
            {
                moveDirection.Normalize();
            }

            float targetSpeed = _runAction.IsPressed() ? _runSpeed : _walkSpeed;
            HorizontalSpeed = moveDirection.magnitude * targetSpeed;
            if (_faceMovement && moveDirection.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    1f - Mathf.Exp(-_rotationSpeed * Time.deltaTime));
            }

            _verticalVelocity += _gravity * Time.deltaTime;
            Vector3 velocity = moveDirection * targetSpeed + Vector3.up * _verticalVelocity;
            CollisionFlags collisions = _characterController.Move(velocity * Time.deltaTime);
            IsGrounded = (collisions & CollisionFlags.Below) != 0 || CheckGrounded();
        }

        private bool CheckGrounded()
        {
            Vector3 center = transform.TransformPoint(_characterController.center);
            float probeRadius = _characterController.radius * 0.8f;
            float probeDistance = _characterController.height * 0.5f - probeRadius + _groundProbeDistance;
            return Physics.SphereCast(
                center,
                probeRadius,
                Vector3.down,
                out _,
                probeDistance,
                _groundMask,
                QueryTriggerInteraction.Ignore);
        }

        private void CreateInputActions()
        {
            _moveAction = new InputAction("Move", InputActionType.Value);
            _moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            _moveAction.AddBinding("<Gamepad>/leftStick");

            _lookAction = new InputAction("Look", InputActionType.Value);
            _lookAction.AddBinding("<Mouse>/delta");
            _lookAction.AddBinding("<Gamepad>/rightStick").WithProcessor("scaleVector2(x=18,y=18)");

            _runAction = new InputAction("Run", InputActionType.Button);
            _runAction.AddBinding("<Keyboard>/leftShift");
            _runAction.AddBinding("<Gamepad>/leftStickPress");

            _jumpAction = new InputAction("Jump", InputActionType.Button);
            _jumpAction.AddBinding("<Keyboard>/space");
            _jumpAction.AddBinding("<Gamepad>/buttonSouth");
        }
    }
}
