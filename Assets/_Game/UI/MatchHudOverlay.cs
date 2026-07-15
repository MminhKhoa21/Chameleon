using Chameleon.Gameplay.Match;
using UnityEngine;

namespace Chameleon.UI
{
    public sealed class MatchHudOverlay : MonoBehaviour
    {
        [SerializeField] private OfflineMatchController _match;

        private string _label = "Match loading";
        private float _refreshAt;

        public void Configure(OfflineMatchController match)
        {
            _match = match;
        }

        private void Update()
        {
            if (_match == null || Time.unscaledTime < _refreshAt)
            {
                return;
            }

            RefreshLabel();
            _refreshAt = Time.unscaledTime + 0.1f;
        }

        private void OnGUI()
        {
            float width = 360f;
            GUI.Box(new Rect(Screen.width - width - 12f, 12f, width, 72f), _label);
        }

        private void RefreshLabel()
        {
            if (_match == null)
            {
                return;
            }

            int seconds = Mathf.Max(0, Mathf.CeilToInt(_match.SecondsRemaining));
            string timer = $"{seconds / 60:00}:{seconds % 60:00}";
            string result = _match.Winner.HasValue ? $" | Winner {_match.Winner.Value}" : string.Empty;
            string prompt = _match.Phase == MatchPhase.Lobby
                ? "R Role | V Camera | Enter Start"
                : _match.Phase == MatchPhase.Rematch
                    ? "R Role | V Camera | Enter Rematch"
                    : "V Camera | Round in progress";
            _label = $"Round {_match.RoundNumber} | {_match.Phase} | {timer}{result}\nRole {_match.CurrentRole}\n{prompt}";
        }
    }
}
