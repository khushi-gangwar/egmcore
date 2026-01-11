using EGMCore.Domain;
using EGMCore.Infrastructure;

namespace EGMCore.Core
{
    public class UpdateManager
    {
        private readonly StateMachine _sm;

        public UpdateManager(StateMachine sm)
        {
            _sm = sm;
        }

        public void Install(string packagePath)
        {
            if (!File.Exists(packagePath))
            {
                Logger.Error("Update", _sm.CurrentState, "Package not found");
                return;
            }

            _sm.TryTransition(MachineState.UPDATING, "Update started");

            try
            {
                SimulatePreInstall();

                Logger.Info("Update", _sm.CurrentState, "Update successful");
                _sm.TryTransition(MachineState.IDLE, "Update completed");
            }
            catch
            {
                Logger.Error("Update", _sm.CurrentState, "Pre-install failed");
                _sm.TryTransition(MachineState.MAINTENANCE, "Rollback executed");
            }
        }

        private void SimulatePreInstall()
        {
            if (new Random().Next(0, 2) == 0)
                throw new Exception("Pre-install check failed");
        }
    }

}
