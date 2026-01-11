namespace EGMCore.Domain
{
    public static class StateRules
    {
        private static readonly Dictionary<MachineState, MachineState[]> Allowed =
            new()
            {
                [MachineState.IDLE] = new[] { MachineState.RUNNING, MachineState.UPDATING, MachineState.MAINTENANCE },
                [MachineState.RUNNING] = new[] { MachineState.IDLE, MachineState.MAINTENANCE },
                [MachineState.UPDATING] = new[] { MachineState.IDLE, MachineState.MAINTENANCE },
                [MachineState.MAINTENANCE] = new[] { MachineState.IDLE },
                [MachineState.ERROR] = Array.Empty<MachineState>()
            };

        public static bool CanTransition(MachineState from, MachineState to) =>
            Allowed[from].Contains(to);
    }

}
