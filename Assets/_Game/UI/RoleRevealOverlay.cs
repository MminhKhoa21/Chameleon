using Chameleon.Gameplay.Roles;
using UnityEngine;

namespace Chameleon.UI
{
    public sealed class RoleRevealOverlay : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _revealDuration = 2f;

        private string _label = string.Empty;
        private float _visibleUntil;

        public bool IsVisible => Time.unscaledTime < _visibleUntil;

        public void Show(PlayerRole role)
        {
            _label = $"ROLE: {role.ToString().ToUpperInvariant()}";
            _visibleUntil = Time.unscaledTime + _revealDuration;
        }

        private void OnGUI()
        {
            if (!IsVisible)
            {
                return;
            }

            float width = 360f;
            float height = 72f;
            Rect rect = new Rect((Screen.width - width) * 0.5f, 48f, width, height);
            GUI.Box(rect, _label);
        }
    }
}
