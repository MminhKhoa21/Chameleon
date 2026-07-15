using UnityEngine;

namespace Chameleon.Gameplay.Camouflage
{
    public sealed class HiderCamouflageAppearance : MonoBehaviour
    {
        private const int ZoneCount = 6;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int MetallicId = Shader.PropertyToID("_Metallic");
        private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");

        [SerializeField] private Renderer[] _zoneRenderers = new Renderer[ZoneCount];

        private readonly ushort[] _surfaceIds = new ushort[ZoneCount];
        private readonly MaterialPropertyBlock[] _propertyBlocks = new MaterialPropertyBlock[ZoneCount];

        public void Configure(
            Renderer head,
            Renderer torso,
            Renderer leftArm,
            Renderer rightArm,
            Renderer leftLeg,
            Renderer rightLeg)
        {
            _zoneRenderers = new[] { head, torso, leftArm, rightArm, leftLeg, rightLeg };
            InitializePropertyBlocks();
        }

        public bool ApplySample(
            BodyZone zone,
            ushort surfaceId,
            Color baseColor,
            float metallic,
            float smoothness)
        {
            int index = (int)zone;
            if (surfaceId == 0 || !IsValidZone(index))
            {
                return false;
            }

            MaterialPropertyBlock block = GetPropertyBlock(index);
            block.SetColor(BaseColorId, baseColor);
            block.SetFloat(MetallicId, Mathf.Clamp01(metallic));
            block.SetFloat(SmoothnessId, Mathf.Clamp01(smoothness));
            _zoneRenderers[index].SetPropertyBlock(block);
            _surfaceIds[index] = surfaceId;
            return true;
        }

        public ushort GetSurfaceId(BodyZone zone)
        {
            int index = (int)zone;
            return index >= 0 && index < ZoneCount ? _surfaceIds[index] : (ushort)0;
        }

        public void ResetAll()
        {
            for (int i = 0; i < ZoneCount; i++)
            {
                _surfaceIds[i] = 0;
                if (_zoneRenderers != null && i < _zoneRenderers.Length && _zoneRenderers[i] != null)
                {
                    _zoneRenderers[i].SetPropertyBlock(null);
                }

                _propertyBlocks[i]?.Clear();
            }
        }

        private void Awake()
        {
            InitializePropertyBlocks();
        }

        private void InitializePropertyBlocks()
        {
            for (int i = 0; i < ZoneCount; i++)
            {
                if (_propertyBlocks[i] == null)
                {
                    _propertyBlocks[i] = new MaterialPropertyBlock();
                }
            }
        }

        private MaterialPropertyBlock GetPropertyBlock(int index)
        {
            if (_propertyBlocks[index] == null)
            {
                _propertyBlocks[index] = new MaterialPropertyBlock();
            }

            _zoneRenderers[index].GetPropertyBlock(_propertyBlocks[index]);
            return _propertyBlocks[index];
        }

        private bool IsValidZone(int index)
        {
            return index >= 0 &&
                   index < ZoneCount &&
                   _zoneRenderers != null &&
                   _zoneRenderers.Length == ZoneCount &&
                   _zoneRenderers[index] != null;
        }
    }
}
