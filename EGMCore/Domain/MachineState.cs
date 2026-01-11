namespace EGMCore.Domain
{
    public enum MachineState
    {
        IDLE,          // Machine powered, no game running
        RUNNING,       // Game is actively running
        MAINTENANCE,   // Door open, device failure, operator action
        UPDATING,      // Game update in progress
        ERROR          // Optional: unrecoverable fault
    }
}
