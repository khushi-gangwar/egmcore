using EGMCore.Infrastructure;

namespace EGMCore.Domain
{
    public class StateMachine
    {
        public MachineState CurrentState { get; private set; } = MachineState.IDLE;

        public bool TryTransition(MachineState newState, string reason)
        {
            if (CurrentState == newState)
                return true; 

            if (!StateRules.CanTransition(CurrentState, newState))
            {
                Logger.Error(
                    "InvalidTransition",
                    CurrentState,
                    $"Attempted {CurrentState} → {newState}"
                );
                return false;
            }

            Logger.Info(
                "StateTransition",
                CurrentState,
                $"{CurrentState} → {newState} | {reason}"
            );

            CurrentState = newState;
            return true;
        }
    }

}
