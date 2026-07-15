using Chameleon.Gameplay.Match;
using Chameleon.Gameplay.Roles;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Chameleon.Gameplay.Camouflage
{
    public sealed class CamouflageSampler : MonoBehaviour
    {
        [SerializeField] private Transform _cameraTransform;
        [SerializeField] private OfflineRoleController _roles;
        [SerializeField] private OfflineMatchController _match;
        [SerializeField, Min(0.1f)] private float _maximumDistance = 4f;
        [SerializeField, Min(0f)] private float _sampleCooldown = 0.5f;
        [SerializeField] private LayerMask _surfaceMask = (1 << 9) | (1 << 10);
        [SerializeField] private LayerMask _raycastMask = ~(1 << 8);

        private InputAction _sampleAction;
        private Collider _cachedCollider;
        private CamouflageSurface _cachedSurface;
        private CamouflageSurface _previewSurface;
        private float _nextSampleAt;
        private MatchPhase _previousPhase;

        public bool IsEligible =>
            _roles != null &&
            _match != null &&
            _roles.CurrentRole == PlayerRole.Hider &&
            (_match.Phase == MatchPhase.Hiding || _match.Phase == MatchPhase.Hunting);

        public bool HasPreview => _previewSurface != null;
        public ushort PreviewSurfaceId => HasPreview ? _previewSurface.SurfaceId : (ushort)0;
        public Color PreviewColor => HasPreview ? _previewSurface.BaseColor : Color.clear;
        public SurfaceCategory PreviewCategory =>
            HasPreview ? _previewSurface.Category : SurfaceCategory.Concrete;
        public bool HasSample { get; private set; }
        public ushort SampledSurfaceId { get; private set; }
        public Color SampledColor { get; private set; }
        public SurfaceCategory SampledCategory { get; private set; }
        public float SampledMetallic { get; private set; }
        public float SampledSmoothness { get; private set; }
        public float CooldownRemaining => Mathf.Max(0f, _nextSampleAt - Time.unscaledTime);

        public void Configure(
            Transform cameraTransform,
            OfflineRoleController roles,
            OfflineMatchController match)
        {
            _cameraTransform = cameraTransform;
            _roles = roles;
            _match = match;
        }

        public bool TrySample(Ray ray)
        {
            if (!IsEligible || CooldownRemaining > 0f || !TryResolveSurface(ray, out CamouflageSurface surface))
            {
                return false;
            }

            SetPreview(surface);
            CommitPreview();
            return true;
        }

        public void ClearSample()
        {
            HasSample = false;
            SampledSurfaceId = 0;
            SampledColor = Color.clear;
            SampledCategory = SurfaceCategory.Concrete;
            SampledMetallic = 0f;
            SampledSmoothness = 0f;
        }

        private void Awake()
        {
            _sampleAction = new InputAction("Sample Surface", InputActionType.Button);
            _sampleAction.AddBinding("<Keyboard>/e");
            _sampleAction.AddBinding("<Gamepad>/buttonWest");
        }

        private void Start()
        {
            _previousPhase = _match.Phase;
        }

        private void OnEnable()
        {
            _sampleAction.Enable();
        }

        private void OnDisable()
        {
            _sampleAction.Disable();
            ClearPreview();
        }

        private void OnDestroy()
        {
            _sampleAction.Dispose();
        }

        private void Update()
        {
            MatchPhase phase = _match.Phase;
            if (phase != _previousPhase)
            {
                _previousPhase = phase;
                if (phase == MatchPhase.RoleReveal)
                {
                    ClearSample();
                }
            }

            if (!IsEligible || _cameraTransform == null)
            {
                ClearPreview();
                return;
            }

            Ray cameraRay = new Ray(_cameraTransform.position, _cameraTransform.forward);
            if (TryResolveSurface(cameraRay, out CamouflageSurface surface))
            {
                SetPreview(surface);
            }
            else
            {
                ClearPreview();
            }

            if (_sampleAction.WasPressedThisFrame() && HasPreview && CooldownRemaining <= 0f)
            {
                CommitPreview();
            }
        }

        private bool TryResolveSurface(Ray ray, out CamouflageSurface surface)
        {
            surface = null;
            if (!Physics.Raycast(
                    ray,
                    out RaycastHit hit,
                    _maximumDistance,
                    _raycastMask,
                    QueryTriggerInteraction.Ignore))
            {
                return false;
            }

            if ((_surfaceMask.value & (1 << hit.collider.gameObject.layer)) == 0)
            {
                return false;
            }

            if (_cachedCollider != hit.collider)
            {
                _cachedCollider = hit.collider;
                _cachedSurface = hit.collider.GetComponentInParent<CamouflageSurface>();
            }

            surface = _cachedSurface;
            return surface != null;
        }

        private void SetPreview(CamouflageSurface surface)
        {
            _previewSurface = surface;
        }

        private void ClearPreview()
        {
            _previewSurface = null;
        }

        private void CommitPreview()
        {
            HasSample = true;
            SampledSurfaceId = _previewSurface.SurfaceId;
            SampledColor = _previewSurface.BaseColor;
            SampledCategory = _previewSurface.Category;
            SampledMetallic = _previewSurface.Metallic;
            SampledSmoothness = _previewSurface.Smoothness;
            _nextSampleAt = Time.unscaledTime + _sampleCooldown;
        }
    }
}
