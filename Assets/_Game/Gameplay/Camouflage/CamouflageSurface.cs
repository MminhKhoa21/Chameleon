using UnityEngine;

namespace Chameleon.Gameplay.Camouflage
{
    public sealed class CamouflageSurface : MonoBehaviour
    {
        [SerializeField, Range(1, ushort.MaxValue)] private int _surfaceId = 1;
        [SerializeField] private Color _baseColor = Color.white;
        [SerializeField] private SurfaceCategory _category;
        [SerializeField, Range(0f, 1f)] private float _metallic;
        [SerializeField, Range(0f, 1f)] private float _smoothness = 0.25f;

        public ushort SurfaceId => (ushort)_surfaceId;
        public Color BaseColor => _baseColor;
        public SurfaceCategory Category => _category;
        public float Metallic => _metallic;
        public float Smoothness => _smoothness;

        public void Configure(
            ushort surfaceId,
            Color baseColor,
            SurfaceCategory category,
            float metallic,
            float smoothness)
        {
            _surfaceId = Mathf.Max(1, surfaceId);
            _baseColor = baseColor;
            _category = category;
            _metallic = Mathf.Clamp01(metallic);
            _smoothness = Mathf.Clamp01(smoothness);
        }

        private void OnValidate()
        {
            _surfaceId = Mathf.Clamp(_surfaceId, 1, ushort.MaxValue);
        }
    }
}
