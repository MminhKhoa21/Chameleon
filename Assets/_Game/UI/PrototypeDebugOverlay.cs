using Chameleon.Gameplay.Characters;
using Chameleon.Gameplay.Roles;
using UnityEngine;

namespace Chameleon.UI
{
    public sealed class PrototypeDebugOverlay : MonoBehaviour
    {
        [SerializeField] private HiderController _hider;
        [SerializeField] private SeekerController _seeker;
        [SerializeField] private OfflineRoleController _roles;
        private float _elapsed;
        private int _frames;
        private string _label = "Project Chameleon";

        public void Configure(
            HiderController hider,
            SeekerController seeker,
            OfflineRoleController roles)
        {
            _hider = hider;
            _seeker = seeker;
            _roles = roles;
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
            bool isHider = _roles == null || _roles.CurrentRole == PlayerRole.Hider;
            float speed = isHider && _hider != null
                ? _hider.HorizontalSpeed
                : _seeker != null ? _seeker.HorizontalSpeed : 0f;
            bool grounded = isHider && _hider != null
                ? _hider.IsGrounded
                : _seeker != null && _seeker.IsGrounded;
            string role = _roles != null ? _roles.CurrentRole.ToString() : "Hider";
            _label = $"Project Chameleon 0.0.1 | {role}\nFPS {fps:0} | Speed {speed:0.0} | Grounded {grounded}\nWASD Move | Shift Run | Space Jump | Mouse Look | R Switch Role";
            _elapsed = 0f;
            _frames = 0;
        }

        private void OnGUI()
        {
            GUI.Box(new Rect(12f, 12f, 430f, 70f), _label);
        }
    }
}
