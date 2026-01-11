using EGMCore.Domain;
using EGMCore.Infrastructure;

namespace EGMCore.Core
{
    public class DoorSignalHandler
    {
        private readonly StateMachine _sm;
        private readonly GameController _game;

        public DoorSignalHandler(StateMachine sm, GameController game)
        {
            _sm = sm;
            _game = game;
        }

        public void DoorOpened()
        {
            if (_sm.CurrentState == MachineState.MAINTENANCE)
                return;

            Logger.Error(
                "DoorOpened",
                _sm.CurrentState,
                "Door opened – entering maintenance mode"
            );

            _game.Stop();
            _sm.TryTransition(MachineState.MAINTENANCE, "Security door open");
        }
    }

}
