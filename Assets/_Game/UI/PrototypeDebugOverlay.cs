using Chameleon.Gameplay.Characters;
using UnityEngine;

namespace Chameleon.UI
{
    public sealed class PrototypeDebugOverlay : MonoBehaviour
    {
        [SerializeField] private HiderController _hider;
        private float _elapsed;
        private int _frames;
        private string _label = "Project Chameleon";

        public void Configure(HiderController hider)
        {
            _hider = hider;
        }

        private void Update()
        {
            _elapsed += Time.unscaledDeltaTime;
            _frames++;
            if (_elapsed < 0.5f)
            {
                return;
            }

            float fps = _frames / _elapsed;
            float speed = _hider != null ? _hider.HorizontalSpeed : 0f;
            bool grounded = _hider != null && _hider.IsGrounded;
            _label = $"Project Chameleon 0.0.1\nFPS {fps:0} | Speed {speed:0.0} | Grounded {grounded}\nWASD Move | Shift Run | Space Jump | Mouse Orbit";
            _elapsed = 0f;
            _frames = 0;
        }

        private void OnGUI()
        {
            GUI.Box(new Rect(12f, 12f, 430f, 70f), _label);
        }
    }
}
