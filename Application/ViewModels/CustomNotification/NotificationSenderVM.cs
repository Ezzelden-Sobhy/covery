namespace Application.ViewModels.CustomNotification;

public class NotificationSenderVM
{
    public int MessageId { get; set; }
    public string Title { get; set; }

    public string Body { get; set; }

    public bool IsPinned { get; set; }

    public bool IsTest { get; set; }
    public string? Email { get; set; }
    public string Langauge { get; set; }
}
