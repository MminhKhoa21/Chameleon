using Chameleon.Gameplay.Characters;
using Chameleon.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Chameleon.Gameplay.Roles
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class OfflineRoleController : MonoBehaviour
    {
        [SerializeField] private PlayerRole _initialRole = PlayerRole.Hider;
        [SerializeField] private Transform _hiderSpawn;
        [SerializeField] private Transform _seekerSpawn;
        [SerializeField] private HiderController _hiderController;
        [SerializeField] private SeekerController _seekerController;
        [SerializeField] private ThirdPersonOrbitCamera _thirdPersonCamera;
        [SerializeField] private FirstPersonCamera _firstPersonCamera;
        [SerializeField] private RoleRevealOverlay _roleReveal;
        [SerializeField] private GameObject _offlineHiderTarget;
        [SerializeField] private CameraViewMode _hiderViewMode = CameraViewMode.ThirdPerson;
        [SerializeField] private CameraViewMode _seekerViewMode = CameraViewMode.FirstPerson;

        private CharacterController _characterController;
        private InputAction _switchRoleAction;
        private InputAction _switchViewAction;
        private bool _initialized;
        private bool _movementAllowed = true;
        private bool _roleSwitchAllowed = true;

        public PlayerRole CurrentRole { get; private set; }
        public CameraViewMode CurrentViewMode { get; private set; }
        public Vector2 LookInput =>
            CurrentRole == PlayerRole.Hider ? _hiderController.LookInput : _seekerController.LookInput;

        public void Initialize()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            ApplyRole(_initialRole);
        }

        public void RespawnCurrentRole()
        {
            ApplyRole(CurrentRole);
        }

        public void SetMovementAllowed(bool allowed)
        {
            _movementAllowed = allowed;
            bool isHider = CurrentRole == PlayerRole.Hider;
            _hiderController.enabled = allowed && isHider;
            _seekerController.enabled = allowed && !isHider;
        }

        public void SetRoleSwitchAllowed(bool allowed)
        {
            _roleSwitchAllowed = allowed;
        }

        public void Configure(
            Transform hiderSpawn,
            Transform seekerSpawn,
            HiderController hiderController,
            SeekerController seekerController,
            ThirdPersonOrbitCamera thirdPersonCamera,
            FirstPersonCamera firstPersonCamera,
            RoleRevealOverlay roleReveal,
            GameObject offlineHiderTarget)
        {
            _hiderSpawn = hiderSpawn;
            _seekerSpawn = seekerSpawn;
            _hiderController = hiderController;
            _seekerController = seekerController;
            _thirdPersonCamera = thirdPersonCamera;
            _firstPersonCamera = firstPersonCamera;
            _roleReveal = roleReveal;
            _offlineHiderTarget = offlineHiderTarget;
        }

        public void ApplyCameraView(CameraViewMode viewMode)
        {
            CurrentViewMode = viewMode;
            if (CurrentRole == PlayerRole.Hider)
            {
                _hiderViewMode = viewMode;
            }
            else
            {
                _seekerViewMode = viewMode;
            }

            bool thirdPerson = viewMode == CameraViewMode.ThirdPerson;
            _thirdPersonCamera.enabled = thirdPerson;
            _firstPersonCamera.enabled = !thirdPerson;
            _hiderController.SetFaceMovement(thirdPerson);
            _seekerController.SetFaceMovement(thirdPerson);
        }

        public void ApplyRole(PlayerRole role)
        {
            CurrentRole = role;
            _hiderController.SetCamera(_thirdPersonCamera.transform);
            _seekerController.SetCamera(_thirdPersonCamera.transform);
            _hiderController.enabled = false;
            _seekerController.enabled = false;
            _thirdPersonCamera.enabled = false;
            _firstPersonCamera.enabled = false;
            if (_offlineHiderTarget != null)
            {
                _offlineHiderTarget.SetActive(role == PlayerRole.Seeker);
            }

            Transform spawn = role == PlayerRole.Hider ? _hiderSpawn : _seekerSpawn;
            if (spawn != null)
            {
                _characterController.enabled = false;
                transform.SetPositionAndRotation(spawn.position, spawn.rotation);
                _characterController.enabled = true;
            }

            bool isHider = role == PlayerRole.Hider;
            _hiderController.enabled = _movementAllowed && isHider;
            _seekerController.enabled = _movementAllowed && !isHider;
            ApplyCameraView(isHider ? _hiderViewMode : _seekerViewMode);
            _roleReveal.Show(role);
        }

        private void Awake()
        {
            _characterController = GetComponent<CharacterController>();
            _switchRoleAction = new InputAction("Switch Role", InputActionType.Button, "<Keyboard>/r");
            _switchViewAction = new InputAction("Switch Camera View", InputActionType.Button, "<Keyboard>/v");
        }

        private void Start()
        {
            Initialize();
        }

        private void OnEnable()
        {
            _switchRoleAction.Enable();
            _switchViewAction.Enable();
        }

        private void OnDisable()
        {
            _switchRoleAction.Disable();
            _switchViewAction.Disable();
        }

        private void OnDestroy()
        {
            _switchRoleAction.Dispose();
            _switchViewAction.Dispose();
        }

        private void Update()
        {
            if (_roleSwitchAllowed && _switchRoleAction.WasPressedThisFrame())
            {
                ApplyRole(CurrentRole == PlayerRole.Hider ? PlayerRole.Seeker : PlayerRole.Hider);
            }

            if (_switchViewAction.WasPressedThisFrame())
            {
                ApplyCameraView(
                    CurrentViewMode == CameraViewMode.FirstPerson
                        ? CameraViewMode.ThirdPerson
                        : CameraViewMode.FirstPerson);
            }
        }
    }
}
