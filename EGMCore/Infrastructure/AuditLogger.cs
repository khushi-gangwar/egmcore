namespace EGMCore.Infrastructure
{
    public static class AuditLogger
    {
        public static void Log(string who, string action)
        {
            Console.WriteLine(
                $"[AUDIT] {DateTime.Now} | {who} | {action}"
            );
        }
    }

}
