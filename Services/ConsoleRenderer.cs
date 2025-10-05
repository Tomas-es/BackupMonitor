public class ConsoleRenderer
{
    public void Render(List<BackupStatus> backups)
    {
        foreach (var backup in backups)
        {
            Console.ForegroundColor = backup.HasRecent ? ConsoleColor.Blue : ConsoleColor.Red;
            Console.WriteLine(backup.Name);
            Console.ResetColor();

            foreach (var result in backup.Results.OrderByDescending(r => r.date))
            {
                Console.ForegroundColor = result.success ? ConsoleColor.Green : ConsoleColor.Red;
                Console.WriteLine($"  {result.date:yyyy-MM-dd HH:mm} - {(result.success ? "OK" : "ERROR")}");
            }

            Console.ResetColor();
            Console.WriteLine();
        }
    }
}
