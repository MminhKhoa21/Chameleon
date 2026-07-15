using Chameleon.Gameplay.Roles;
using Chameleon.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Chameleon.Gameplay.Match
{
    public sealed class OfflineMatchController : MonoBehaviour
    {
        [Header("Round Timing")]
        [SerializeField, Min(0f)] private float _roleRevealDuration = 2f;
        [SerializeField, Min(0f)] private float _hidingDuration = 15f;
        [SerializeField, Min(1f)] private float _huntingDuration = 240f;
        [SerializeField, Min(0f)] private float _postMatchDuration = 3f;
        [SerializeField] private OfflineRoleController _roles;
        [SerializeField] private MatchHudOverlay _hud;

        private OfflineMatchStateMachine _stateMachine;
        private InputAction _startRoundAction;

        public MatchPhase Phase => _stateMachine.Phase;
        public float SecondsRemaining => _stateMachine.SecondsRemaining;
        public PlayerRole? Winner => _stateMachine.Winner;
        public int RoundNumber => _stateMachine.RoundNumber;
        public PlayerRole CurrentRole => _roles.CurrentRole;

        public void Configure(OfflineRoleController roles, MatchHudOverlay hud)
        {
            _roles = roles;
            _hud = hud;
        }

        public bool StartRound()
        {
            _roles.Initialize();
            if (!_stateMachine.StartRound())
            {
                return false;
            }

            _roles.RespawnCurrentRole();
            return true;
        }

        public bool CompleteRound(PlayerRole winner)
        {
            return _stateMachine.CompleteRound(winner);
        }

        private void Awake()
        {
            _stateMachine = new OfflineMatchStateMachine(
                _roleRevealDuration,
                _hidingDuration,
                _huntingDuration,
                _postMatchDuration);
            _stateMachine.PhaseChanged += ApplyPhaseRules;

            _startRoundAction = new InputAction("Start Round", InputActionType.Button);
            _startRoundAction.AddBinding("<Keyboard>/enter");
            _startRoundAction.AddBinding("<Gamepad>/start");
        }

        private void Start()
        {
            _roles.Initialize();
            _hud.Configure(this);
            ApplyPhaseRules(MatchPhase.Lobby);
        }

        private void OnEnable()
        {
            _startRoundAction.Enable();
        }

        private void OnDisable()
        {
            _startRoundAction.Disable();
        }

        private void OnDestroy()
        {
            _stateMachine.PhaseChanged -= ApplyPhaseRules;
            _startRoundAction.Dispose();
        }

        private void Update()
        {
            if (_startRoundAction.WasPressedThisFrame())
            {
                StartRound();
            }

            _stateMachine.Tick(Time.deltaTime);
        }

        private void ApplyPhaseRules(MatchPhase phase)
        {
            bool roleSelectionAllowed = phase == MatchPhase.Lobby || phase == MatchPhase.Rematch;
            bool movementAllowed = phase == MatchPhase.Hunting ||
                                   phase == MatchPhase.Hiding && _roles.CurrentRole == PlayerRole.Hider;
            _roles.SetRoleSwitchAllowed(roleSelectionAllowed);
            _roles.SetMovementAllowed(movementAllowed);
        }
    }
}
