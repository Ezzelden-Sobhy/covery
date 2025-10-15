using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.CustomNotification;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.UnitOfWork;
using DocumentFormat.OpenXml.Wordprocessing;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.ManageUser;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.Formula.Functions;
using X.PagedList;

namespace Application.Service.Implementation;

public class CustomNotificationService : ServiceBase<CustomNotification>, ICustomNotificationService
{
    private readonly IMapper _mapper;
    private readonly UnitOfWork _UoW;
    private readonly INotificationService _notificationService;
    private readonly UserManager<ApplicationUser> _userManager;
    public CustomNotificationService(IMapper mapper, UnitOfWork uoW, INotificationService notificationService, UserManager<ApplicationUser> userManager)
    {
        _mapper = mapper;
        _UoW = uoW;
        _notificationService = notificationService;
        _userManager = userManager;
    }


    public async Task<bool> AddCustomNotificationkAsync(CustomNotificationVM customNotificationVM)
    {
        try
        {
            var customNotification = _mapper.Map<CustomNotification>(customNotificationVM);


            await _UoW.CustomNotificationRepository.AddAsync(customNotification);
            if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
            {
                PushLog(Message(CommandResultType.CreationSuccess));
                return true;
            }
        }
        catch (Exception ex)
        {

        }
        PushLog(Message(CommandResultType.CreationFailed));

        return false;
    }

    public async Task<bool> CustomNotificationAnyAsync(int id)
    {
        return await _UoW.CustomNotificationRepository.Any(e => e.Id == id);
    }

    public async Task<bool> DeleteCustomNotificationAsync(int id)
    {
        try
        {
            var customNotification = await _UoW.CustomNotificationRepository.GetByIdAsync(id);
            if (customNotification != null)
            {

                customNotification.Deleted = true;
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));
                    return true;
                }
            }

        }
        catch (Exception ex)
        {

        }
        PushLog(Message(CommandResultType.DeleteFailed));

        return false;
    }

    public async Task<CustomNotificationVM?> GetCustomNotificationAsync(int id)
    {
        return await _UoW.CustomNotificationRepository.GetFirstProjectionAsync<CustomNotificationVM>(config: _mapper.ConfigurationProvider,
        predicate: e => e.Id == id);
    }

    public async Task<IEnumerable<CustomNotificationVM>> GetCustomNotificationsAsync()
    {
        return await _UoW.CustomNotificationRepository.GetProjectionAsync<CustomNotificationVM>(config: _mapper.ConfigurationProvider,predicate: e=> !e.Deleted,
                                                       orderBy: e => e.OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id));
    }

    public async Task<bool> SendNotification(int notificationId)
    {
        var notification = await _UoW.CustomNotificationRepository.GetFirstAsync(s => !s.Hidden && s.Id == notificationId);

        if (notification != null)
        {
            var users = await _userManager.Users
                .Where(u => u.Active)
                .Select(u => new
                {
                    u.Id,
                    Language = u.LoginInfo.Language,
                })
                .ToListAsync();

            if (users == null || users.Count == 0)
                return false;

            bool englishResult = false;
            bool arabicResult = false;

            //if (users.Any(e => e.Language == Languages.EnglishLangauge))
            //{
            //    englishResult = await _notificationService.SendCustomNotificationV2(new NotificationSenderVM()
            //    {
            //        Title = notification.Title,
            //        Body = notification.Content,
            //        MessageId = notification.Id,
            //        Langauge = Languages.EnglishLangauge,
            //    });
            //}

            //if (users.Any(e => e.Language == Languages.ArabicLangauge))
            //{
            //    arabicResult = await _notificationService.SendCustomNotificationV2(new NotificationSenderVM()
            //    {
            //        Title = notification.Title,
            //        Body = notification.Content,
            //        MessageId = notification.Id,
            //        Langauge = Languages.ArabicLangauge,
            //    });
            //}


            var notifications = users.Select(e => e.Id).Select(u => new UserNotification()
            {
                EnTitle = notification.Title,
                 ArTitle= notification.Title,
                EnMessage = notification.Content,
                ArMessage = notification.Content,
                UserId = u,
                Seen = false,
                Deleted = false,
                Hidden = false,
            }).ToList();

            await _UoW.UserNotificationRepository.AddRangeAsync(notifications);

            notification.SentCount++;
            _UoW.CustomNotificationRepository.Update(notification);
            if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
            {
                PushLog(Message(CommandResultType.UpdateSuccess));
                return true;
            }



        }

        PushLog(Message(CommandResultType.UpdateFailed));
        return false;
    }


    public async Task<bool> UpdateCustomNotificationAsync(CustomNotificationVM customNotificationVM)
    {
        try
        {
            var customNotification = _mapper.Map<CustomNotification>(customNotificationVM);
            _UoW.CustomNotificationRepository.Update(customNotification, e => e.CreatedOnUtc, e => e.SentCount);
            if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
            {
                PushLog(Message(CommandResultType.UpdateSuccess));
                return true;
            }
        }
        catch (Exception ex)
        {

        }
        PushLog(Message(CommandResultType.UpdateFailed));

        return false;
    }


    public async Task<IPagedList<NotificationDto>> GetUserNotificationsAsync(string userId, string language, int pageNumber, int pageSize)
    {
        var notificationsQuery = _UoW.UserNotificationRepository.GetQuery()
            .Where(e => e.UserId == userId)
            .OrderByDescending(e => e.CreatedOnUtc)
            .ProjectTo<NotificationDto>(_mapper.ConfigurationProvider, new { language });

        var notificationsPagedList = await notificationsQuery.ToPagedListAsync(pageNumber, pageSize);
        return notificationsPagedList;
    }
    public async Task<bool> MarkAllAsReadAsync(string userId, bool markAll)
    {
        if(!markAll)
            return false;   

        var UserNotifications = await _UoW.UserNotificationRepository.GetAsync(e => e.UserId == userId && e.Seen == false, isTracked: false);

        if(UserNotifications == null || UserNotifications.Count() == 0)
            return true;

        UserNotifications.ToList().ForEach(e => e.Seen = true);
        _UoW.UserNotificationRepository.UpdateRange(UserNotifications);
        if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
        {
            PushLog(Message(CommandResultType.UpdateSuccess));
            return true;
        }

        PushLog(Message(CommandResultType.UpdateFailed));
        return false;
    }



    public async Task<bool> HasNotifications(string userId)
    {

        var hasNotifications = await _UoW.UserNotificationRepository.Any(e => e.UserId == userId && e.Seen == false);

        if(hasNotifications)
            return true;

        return false;
    }




    private async Task<bool> MarkNotificationsAsSeen(List<int> ids)
    {
        var userNotifications = await _UoW.UserNotificationRepository.GetQuery().Where(e => ids.Contains(e.Id) && !e.Seen).ToListAsync();

        userNotifications.ForEach(un => un.Seen = true);
        _UoW.UserNotificationRepository.UpdateRange(userNotifications);

        if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
        {
            PushLog(Message(CommandResultType.UpdateSuccess));
            return true;
        }
        PushLog(Message(CommandResultType.UpdateFailed));
        return false;
    }

}
