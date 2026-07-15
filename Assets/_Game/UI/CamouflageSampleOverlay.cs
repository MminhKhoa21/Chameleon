using Chameleon.Gameplay.Camouflage;
using UnityEngine;

namespace Chameleon.UI
{
    public sealed class CamouflageSampleOverlay : MonoBehaviour
    {
        [SerializeField] private CamouflageSampler _sampler;
        [SerializeField] private CamouflageBodyController _body;

        private string _label = "Surface sampling unavailable";
        private Color _swatchColor = Color.clear;
        private float _refreshAt;

        public void Configure(CamouflageSampler sampler, CamouflageBodyController body)
        {
            _sampler = sampler;
            _body = body;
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
            GUI.Box(new Rect(12f, Screen.height - 158f, 450f, 146f), _label);
            if (_sampler != null && (_sampler.HasPreview || _sampler.HasSample))
            {
                Color previous = GUI.color;
                GUI.color = _swatchColor;
                GUI.Box(new Rect(24f, Screen.height - 142f, 46f, 46f), string.Empty);
                GUI.color = previous;
            }
        }

        private void RefreshLabel()
        {
            if (!_sampler.IsEligible)
            {
                _label = "Body Camouflage | Hider only during Hiding / Hunting\n" + ZoneStatus();
                _swatchColor = Color.clear;
                return;
            }

            if (_sampler.HasPreview)
            {
                string cooldown = _sampler.CooldownRemaining > 0f
                    ? $"Cooldown {_sampler.CooldownRemaining:0.0}s"
                    : "E Sample";
                string stored = _sampler.HasSample ? $" | Stored {_sampler.SampledSurfaceId:00}" : string.Empty;
                _label = $"Surface {_sampler.PreviewSurfaceId:00} | {_sampler.PreviewCategory}{stored} | {cooldown}\n" + ZoneStatus();
                _swatchColor = _sampler.PreviewColor;
                return;
            }

            string sample = _sampler.HasSample
                ? $"Stored Surface {_sampler.SampledSurfaceId:00} | {_sampler.SampledCategory}"
                : "Aim at a surface within 4m and press E";
            _label = sample + "\n" + ZoneStatus();
            _swatchColor = _sampler.HasSample ? _sampler.SampledColor : Color.clear;
        }

        private string ZoneStatus()
        {
            if (_body == null)
            {
                return "Body zones unavailable";
            }

            return $"1 Head {_body.GetSurfaceId(BodyZone.Head):00} | 2 Torso {_body.GetSurfaceId(BodyZone.Torso):00}\n" +
                   $"3 LArm {_body.GetSurfaceId(BodyZone.LeftArm):00} | 4 RArm {_body.GetSurfaceId(BodyZone.RightArm):00}\n" +
                   $"5 LLeg {_body.GetSurfaceId(BodyZone.LeftLeg):00} | 6 RLeg {_body.GetSurfaceId(BodyZone.RightLeg):00}\n" +
                   "E Sample | 1-6 Apply | X Reset";
        }
    }
}
