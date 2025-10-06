// Commented using will be probably use
//using System.IO //File class
using System.Text.Json;
using BackupMonitor.Models;
using BackupMonitor.Services;

class Program
{
    static void Main()
    {
        // Load config
        var configText = File.ReadAllText("Config/config.json");
        var config = JsonSerializer.Deserialize<AppConfig>(configText);

        // Load backup names
        var backups = File.ReadAllLines(config.BackupsFile)
                          .Where(l => !string.IsNullOrWhiteSpace(l))
                          .Select(l => l.Trim()).ToList();

        // Load keywords
        var keywords = new Dictionary<string, List<string>>();
        foreach (var program in config.Programs)
        {
            var words = File.ReadAllLines(program.KeywordsFile)
                            .Where(l => !string.IsNullOrWhiteSpace(l))
                            .Select(l => l.Trim()).ToList();
            keywords[program.Name] = words;
        }

        // Fetch emails
        var emailService = new EmailService(config.Imap);
        var emails = emailService.FetchEmailsFromLastDays(14);

        // Analyze
        var analyzer = new BackupAnalyzer(backups, keywords);
        var report = analyzer.Analyze(emails);

        // Display
        var renderer = new ConsoleRenderer();
        renderer.Render(report);
    }
}
