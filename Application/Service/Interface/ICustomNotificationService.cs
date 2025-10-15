using Application.Service.Interface.Base;
using Application.ViewModels;
using Application.ViewModels.CustomNotification;
using X.PagedList;

namespace Application.Service.Interface;

public interface ICustomNotificationService : IService
{
    public Task<bool> AddCustomNotificationkAsync(CustomNotificationVM customNotificationVM);
    public Task<bool> UpdateCustomNotificationAsync(CustomNotificationVM customNotificationVM);
    public Task<bool> DeleteCustomNotificationAsync(int id);
    public Task<CustomNotificationVM?> GetCustomNotificationAsync(int id);
    public Task<IEnumerable<CustomNotificationVM>> GetCustomNotificationsAsync();
    public Task<bool> CustomNotificationAnyAsync(int id);
    public Task<bool> SendNotification(int notificationId);
    public  Task<bool> MarkAllAsReadAsync(string userId, bool markAll);

    public  Task<bool> HasNotifications(string userId);
    public Task<IPagedList<NotificationDto>> GetUserNotificationsAsync(string userId, string language, int pageNumber, int pageSize);
}
