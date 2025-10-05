using MailKit.Net.Imap;
using MailKit.Search;
using MimeKit;

public class EmailService
{
    private readonly ImapSettings _settings;

    public EmailService(ImapSettings settings)
    {
        _settings = settings;
    }

    public List<MimeMessage> FetchEmailsFromLastDays(int days)
    {
        using var client = new ImapClient();
        client.Connect(_settings.Host, _settings.Port, _settings.UseSsl);
        client.Authenticate(_settings.Username, _settings.Password);

        var inbox = client.Inbox;
        inbox.Open(MailKit.FolderAccess.ReadOnly);

        var results = inbox.Search(SearchQuery.DeliveredAfter(DateTime.UtcNow.AddDays(-days)));

        var messages = new List<MimeMessage>();
        foreach (var uid in results)
        {
            messages.Add(inbox.GetMessage(uid));
        }

        client.Disconnect(true);
        return messages;
    }
}
