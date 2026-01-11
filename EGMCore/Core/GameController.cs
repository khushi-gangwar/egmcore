using EGMCore.Domain;
using EGMCore.Infrastructure;

namespace EGMCore.Core
{
    public class GameController
    {
        private readonly StateMachine _sm;
        private CancellationTokenSource? _cts;

        public GameController(StateMachine sm)
        {
            _sm = sm;
        }

        public void Start()
        {
            if (!_sm.TryTransition(MachineState.RUNNING, "Game start requested"))
                return;

            _cts = new CancellationTokenSource();
            Task.Run(() => GameLoop(_cts.Token));
        }

        public void Stop()
        {
            _cts?.Cancel();
            _sm.TryTransition(MachineState.IDLE, "Game stopped");
        }

        private async Task GameLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                Logger.Info("GameLoop", _sm.CurrentState, "Game running...");
                await Task.Delay(2000);
            }

            Logger.Info("GameLoop", _sm.CurrentState, "Game stopped cleanly");
        }
    }

}
