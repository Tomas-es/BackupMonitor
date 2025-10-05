using MimeKit;

public class BackupAnalyzer
{
    private readonly List<string> _backups;
    private readonly Dictionary<string, List<string>> _errorKeywords;

    public BackupAnalyzer(List<string> backups, Dictionary<string, List<string>> errorKeywords)
    {
        _backups = backups;
        _errorKeywords = errorKeywords;
    }

    public List<BackupStatus> Analyze(List<MimeMessage> emails)
    {
        var now = DateTime.UtcNow;
        var results = new List<BackupStatus>();

        foreach (var backup in _backups.OrderBy(b => b))
        {
            var related = emails
                .Where(e => e.Subject.Contains(backup, StringComparison.OrdinalIgnoreCase))
                .Where(e => e.Date.UtcDateTime > now.AddDays(-14))
                .ToList();

            var status = new BackupStatus
            {
                Name = backup,
                HasRecent = related.Any(),
                Results = new List<(DateTime, bool)>()
            };

            foreach (var email in related)
            {
                string subject = MimeKit.Encodings.Rfc2047.DecodeText(email.Subject);
                bool hasError = _errorKeywords
                    .Any(k => k.Value.Any(word =>
                        subject.Contains(word, StringComparison.OrdinalIgnoreCase)));

                status.Results.Add((email.Date.UtcDateTime, !hasError));
            }

            results.Add(status);
        }

        return results;
    }
}
