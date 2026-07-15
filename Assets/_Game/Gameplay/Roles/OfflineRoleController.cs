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

        private CharacterController _characterController;
        private InputAction _switchRoleAction;

        public PlayerRole CurrentRole { get; private set; }

        public void Configure(
            Transform hiderSpawn,
            Transform seekerSpawn,
            HiderController hiderController,
            SeekerController seekerController,
            ThirdPersonOrbitCamera thirdPersonCamera,
            FirstPersonCamera firstPersonCamera,
            RoleRevealOverlay roleReveal)
        {
            _hiderSpawn = hiderSpawn;
            _seekerSpawn = seekerSpawn;
            _hiderController = hiderController;
            _seekerController = seekerController;
            _thirdPersonCamera = thirdPersonCamera;
            _firstPersonCamera = firstPersonCamera;
            _roleReveal = roleReveal;
        }

        public void ApplyRole(PlayerRole role)
        {
            CurrentRole = role;
            _hiderController.enabled = false;
            _seekerController.enabled = false;
            _thirdPersonCamera.enabled = false;
            _firstPersonCamera.enabled = false;

            Transform spawn = role == PlayerRole.Hider ? _hiderSpawn : _seekerSpawn;
            if (spawn != null)
            {
                _characterController.enabled = false;
                transform.SetPositionAndRotation(spawn.position, spawn.rotation);
                _characterController.enabled = true;
            }

            bool isHider = role == PlayerRole.Hider;
            _hiderController.enabled = isHider;
            _seekerController.enabled = !isHider;
            _thirdPersonCamera.enabled = isHider;
            _firstPersonCamera.enabled = !isHider;
            _roleReveal.Show(role);
        }

        private void Awake()
        {
            _characterController = GetComponent<CharacterController>();
            _switchRoleAction = new InputAction("Switch Role", InputActionType.Button, "<Keyboard>/r");
        }

        private void Start()
        {
            ApplyRole(_initialRole);
        }

        private void OnEnable()
        {
            _switchRoleAction.Enable();
        }

        private void OnDisable()
        {
            _switchRoleAction.Disable();
        }

        private void OnDestroy()
        {
            _switchRoleAction.Dispose();
        }

        private void Update()
        {
            if (_switchRoleAction.WasPressedThisFrame())
            {
                ApplyRole(CurrentRole == PlayerRole.Hider ? PlayerRole.Seeker : PlayerRole.Hider);
            }
        }
    }
}
