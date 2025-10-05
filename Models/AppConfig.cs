public class ImapSettings
{
    public string Host { get; set; }
    public int Port { get; set; }
    public bool UseSsl { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
}

public class ProgramConfig
{
    public string Name { get; set; }
    public string KeywordsFile { get; set; }
}

public class AppConfig
{
    public ImapSettings Imap { get; set; }
    public List<ProgramConfig> Programs { get; set; }
    public string BackupsFile { get; set; }
}
