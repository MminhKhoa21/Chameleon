using Chameleon.Gameplay.Match;
using Chameleon.Gameplay.Roles;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Chameleon.Gameplay.Camouflage
{
    public sealed class CamouflageBodyController : MonoBehaviour
    {
        [SerializeField] private OfflineRoleController _roles;
        [SerializeField] private OfflineMatchController _match;
        [SerializeField] private CamouflageSampler _sampler;
        [SerializeField] private HiderCamouflageAppearance _appearance;

        private MatchPhase _previousPhase;

        public bool IsEligible =>
            _roles != null &&
            _match != null &&
            _roles.CurrentRole == PlayerRole.Hider &&
            (_match.Phase == MatchPhase.Hiding || _match.Phase == MatchPhase.Hunting);

        public void Configure(
            OfflineRoleController roles,
            OfflineMatchController match,
            CamouflageSampler sampler,
            HiderCamouflageAppearance appearance)
        {
            _roles = roles;
            _match = match;
            _sampler = sampler;
            _appearance = appearance;
        }

        public bool TryApplySample(BodyZone zone)
        {
            return IsEligible &&
                   _sampler != null &&
                   _sampler.HasSample &&
                   _appearance != null &&
                   _appearance.ApplySample(
                       zone,
                       _sampler.SampledSurfaceId,
                       _sampler.SampledColor,
                       _sampler.SampledMetallic,
                       _sampler.SampledSmoothness);
        }

        public ushort GetSurfaceId(BodyZone zone)
        {
            return _appearance != null ? _appearance.GetSurfaceId(zone) : (ushort)0;
        }

        public void ResetCamouflage()
        {
            _appearance?.ResetAll();
        }

        private void Start()
        {
            _previousPhase = _match != null ? _match.Phase : MatchPhase.Lobby;
        }

        private void Update()
        {
            if (_match != null && _match.Phase != _previousPhase)
            {
                _previousPhase = _match.Phase;
                if (_previousPhase == MatchPhase.RoleReveal)
                {
                    ResetCamouflage();
                }
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            if (keyboard.digit1Key.wasPressedThisFrame) TryApplySample(BodyZone.Head);
            if (keyboard.digit2Key.wasPressedThisFrame) TryApplySample(BodyZone.Torso);
            if (keyboard.digit3Key.wasPressedThisFrame) TryApplySample(BodyZone.LeftArm);
            if (keyboard.digit4Key.wasPressedThisFrame) TryApplySample(BodyZone.RightArm);
            if (keyboard.digit5Key.wasPressedThisFrame) TryApplySample(BodyZone.LeftLeg);
            if (keyboard.digit6Key.wasPressedThisFrame) TryApplySample(BodyZone.RightLeg);
            if (keyboard.xKey.wasPressedThisFrame) ResetCamouflage();
        }
    }
}
