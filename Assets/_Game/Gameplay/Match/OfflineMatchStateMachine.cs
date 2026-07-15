using System;
using Chameleon.Gameplay.Roles;

namespace Chameleon.Gameplay.Match
{
    public sealed class OfflineMatchStateMachine
    {
        private const int MaximumTransitionsPerTick = 8;

        private readonly float _roleRevealDuration;
        private readonly float _hidingDuration;
        private readonly float _huntingDuration;
        private readonly float _postMatchDuration;

        public OfflineMatchStateMachine(
            float roleRevealDuration,
            float hidingDuration,
            float huntingDuration,
            float postMatchDuration)
        {
            _roleRevealDuration = Math.Max(0f, roleRevealDuration);
            _hidingDuration = Math.Max(0f, hidingDuration);
            _huntingDuration = Math.Max(0f, huntingDuration);
            _postMatchDuration = Math.Max(0f, postMatchDuration);
        }

        public event Action<MatchPhase> PhaseChanged;

        public MatchPhase Phase { get; private set; } = MatchPhase.Lobby;
        public float SecondsRemaining { get; private set; }
        public PlayerRole? Winner { get; private set; }
        public int RoundNumber { get; private set; }

        public bool StartRound()
        {
            if (Phase != MatchPhase.Lobby && Phase != MatchPhase.Rematch)
            {
                return false;
            }

            RoundNumber++;
            Winner = null;
            EnterPhase(MatchPhase.RoleReveal, _roleRevealDuration);
            return true;
        }

        public bool CompleteRound(PlayerRole winner)
        {
            if (Phase != MatchPhase.RoleReveal &&
                Phase != MatchPhase.Hiding &&
                Phase != MatchPhase.Hunting)
            {
                return false;
            }

            Winner = winner;
            EnterPhase(MatchPhase.PostMatch, _postMatchDuration);
            return true;
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime <= 0f || !IsTimedPhase(Phase))
            {
                return;
            }

            float timeToConsume = deltaTime;
            for (int transition = 0;
                 transition < MaximumTransitionsPerTick && IsTimedPhase(Phase);
                 transition++)
            {
                if (timeToConsume < SecondsRemaining)
                {
                    SecondsRemaining -= timeToConsume;
                    return;
                }

                timeToConsume -= SecondsRemaining;
                AdvanceTimedPhase();
            }
        }

        private static bool IsTimedPhase(MatchPhase phase)
        {
            return phase == MatchPhase.RoleReveal ||
                   phase == MatchPhase.Hiding ||
                   phase == MatchPhase.Hunting ||
                   phase == MatchPhase.PostMatch;
        }

        private void AdvanceTimedPhase()
        {
            switch (Phase)
            {
                case MatchPhase.RoleReveal:
                    EnterPhase(MatchPhase.Hiding, _hidingDuration);
                    break;
                case MatchPhase.Hiding:
                    EnterPhase(MatchPhase.Hunting, _huntingDuration);
                    break;
                case MatchPhase.Hunting:
                    CompleteRound(PlayerRole.Hider);
                    break;
                case MatchPhase.PostMatch:
                    EnterPhase(MatchPhase.Rematch, 0f);
                    break;
            }
        }

        private void EnterPhase(MatchPhase phase, float duration)
        {
            Phase = phase;
            SecondsRemaining = duration;
            PhaseChanged?.Invoke(phase);
        }
    }
}
