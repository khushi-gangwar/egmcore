using EGMCore.Domain;

namespace EGMCore.Infrastructure
{
    public static class Logger
    {
        public static void Info(string evt, MachineState state, string msg)
        {
            Console.WriteLine(
                $"[{DateTime.UtcNow:O}] [INFO] [{evt}] [STATE={state}] {msg}"
            );
        }

        public static void Error(string evt, MachineState state, string msg)
        {
            Console.WriteLine(
                $"[{DateTime.UtcNow:O}] [ERROR] [{evt}] [STATE={state}] {msg}"
            );
        }
    }


}
