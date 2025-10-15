using Application.ViewModels.CustomNotification;

namespace Application.Service.Interface;

public interface INotificationService
{
    public Task<bool> SendCustomNotification(NotificationSenderVM notificationModel);
    public Task<bool> SendCustomNotificationV2(NotificationSenderVM notificationModel);

}
