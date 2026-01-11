using EGMCore.Domain;
using EGMCore.Infrastructure;

namespace EGMCore.Core
{
    public class OSSettingsManager
    {
        private string _timezone = "UTC";

        public void SetTimezone(string zone)
        {
            if (string.IsNullOrWhiteSpace(zone))
            {
                Logger.Error("OSConfig", MachineState.IDLE, "Invalid timezone");
                return;
            }

            var old = _timezone;
            _timezone = zone;

            AuditLogger.Log("operator", $"Timezone changed {old} → {zone}");
            Logger.Info("OSConfig", MachineState.IDLE, $"Timezone set to {zone}");
        }
    }

}
