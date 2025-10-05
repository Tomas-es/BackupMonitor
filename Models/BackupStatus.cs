public class BackupStatus
{
    public string Name { get; set; }
    public bool HasRecent { get; set; }
    public List<(DateTime date, bool success)> Results { get; set; } = new();
}
