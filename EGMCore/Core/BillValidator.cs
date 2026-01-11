using EGMCore.Domain;
using EGMCore.Infrastructure;

namespace EGMCore.Core
{
    public class BillValidator : IDisposable
    {
        private bool _ackEnabled = true;
        private bool _failureHandled = false;
        private readonly StateMachine _sm;
        private readonly CancellationTokenSource _cts = new();

        public BillValidator(StateMachine sm)
        {
            _sm = sm;
            Task.Run(() => KeepAliveLoop(_cts.Token));
        }

        public void SetAck(bool enabled)
        {
            _ackEnabled = enabled;
            Logger.Info("BillValidator", _sm.CurrentState, $"ACK set to {enabled}");
        }

        private async Task KeepAliveLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                await Task.Delay(10000, token);

                Logger.Info("BillValidatorPing", _sm.CurrentState, "Sending keep-alive");

                if (!_ackEnabled && !_failureHandled)
                {
                    Logger.Error(
                        "BillValidatorTimeout",
                        _sm.CurrentState,
                        "No ACK received – maintenance required"
                    );

                    _sm.TryTransition(MachineState.MAINTENANCE, "Bill validator failure");
                    _failureHandled = true;
                }

                if (_ackEnabled)
                    _failureHandled = false;
            }
        }

        public void Dispose() => _cts.Cancel();
    }

}
