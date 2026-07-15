using Chameleon.Gameplay.Camouflage;
using UnityEngine;

namespace Chameleon.UI
{
    public sealed class CamouflageSampleOverlay : MonoBehaviour
    {
        [SerializeField] private CamouflageSampler _sampler;

        private string _label = "Surface sampling unavailable";
        private Color _swatchColor = Color.clear;
        private float _refreshAt;

        public void Configure(CamouflageSampler sampler)
        {
            _sampler = sampler;
        }

        private void Update()
        {
            if (_sampler == null || Time.unscaledTime < _refreshAt)
            {
                return;
            }

            RefreshLabel();
            _refreshAt = Time.unscaledTime + 0.1f;
        }

        private void OnGUI()
        {
            GUI.Label(new Rect(Screen.width * 0.5f - 6f, Screen.height * 0.5f - 12f, 24f, 24f), "+");
            GUI.Box(new Rect(12f, Screen.height - 94f, 410f, 82f), _label);
            if (_sampler != null && (_sampler.HasPreview || _sampler.HasSample))
            {
                Color previous = GUI.color;
                GUI.color = _swatchColor;
                GUI.Box(new Rect(24f, Screen.height - 78f, 46f, 46f), string.Empty);
                GUI.color = previous;
            }
        }

        private void RefreshLabel()
        {
            if (!_sampler.IsEligible)
            {
                _label = "Surface Sampling\nHider only during Hiding / Hunting";
                _swatchColor = Color.clear;
                return;
            }

            if (_sampler.HasPreview)
            {
                string cooldown = _sampler.CooldownRemaining > 0f
                    ? $"Cooldown {_sampler.CooldownRemaining:0.0}s"
                    : "E Sample";
                string stored = _sampler.HasSample ? $" | Stored {_sampler.SampledSurfaceId:00}" : string.Empty;
                _label = $"Surface {_sampler.PreviewSurfaceId:00} | {_sampler.PreviewCategory}{stored}\n{cooldown}";
                _swatchColor = _sampler.PreviewColor;
                return;
            }

            _label = _sampler.HasSample
                ? $"Stored Surface {_sampler.SampledSurfaceId:00} | {_sampler.SampledCategory}\nAim at a surface within 4m"
                : "Surface Sampling\nAim at a surface within 4m";
            _swatchColor = _sampler.HasSample ? _sampler.SampledColor : Color.clear;
        }
    }
}
