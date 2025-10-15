using Application.Service.Interface;
using Application.ViewModels.CustomNotification;
using Data.Service;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.ManageUser;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System.Net.Http.Headers;
using System.Text;
using Application.Helper;
using Microsoft.AspNetCore.Hosting;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace Application.Service.Implementation;

public class NotificationService : INotificationService
{
    private readonly UnitOfWork _UoW;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IWebHostEnvironment _environment;
    private readonly UserManager<ApplicationUser> _userManage;
    public NotificationService(UnitOfWork uoW, IHttpContextAccessor httpContextAccessor, UserManager<ApplicationUser> userManage, IWebHostEnvironment environment)
    {
        _UoW = uoW;
        _httpContextAccessor = httpContextAccessor;
        _userManage = userManage;
        _environment = environment;
    }
   
    public async Task<bool> SendCustomNotification(NotificationSenderVM notificationModel)
    {

        try
        {
            FcmSettings settings = new() { SenderId = Config.FcmSenderId, ServerKey = Config.FcmServerKey };

            HttpClient httpClient = new HttpClient();
            string authorizationKey = string.Format("key={0}", settings.ServerKey);
            httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", authorizationKey);
            httpClient.DefaultRequestHeaders.Accept
                .Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var notificationPayload = new GoogleNotification.NotificationPayload();
            notificationPayload.Title = notificationModel.Title;
            notificationPayload.Body = notificationModel.Body;

            GoogleNotification notification = new GoogleNotification();
            string deviceToken = string.Empty;

            deviceToken = "/topics/" + notificationModel.Langauge;

            notification.To = deviceToken;

            notification.Data = notificationPayload;
            notification.Notification = notificationPayload;
            var content = JsonSerializer.Serialize(notification);

            var (response, msg) = await SendToFcmTopic(settings, httpClient, content);

            if (!response)
            {
                await AddLog(msg);
                return false;
            }

            return true;

        }
        catch (Exception ex)
        {
            await AddLog(ex.Message);
            return false;
        }
    }

    
    
    public async Task<bool> SendCustomNotificationV2(NotificationSenderVM notificationModel)
    {
        try
        {
            var (response, msg) = await SendToFcmTopicV2(notificationModel.Title, notificationModel.Body, notificationModel.Langauge);

            if (!response)
            {
                await AddLog(msg);
                return false;
            }
            return true;
        }
        catch (Exception ex)
        {
            await AddLog(ex.Message);
            return false;
        }
    }

    
    private static async Task<(bool response, string msg)> SendToFcmTopic(FcmSettings settings, HttpClient http, string content)
    {
        var fcmUrl = "https://fcm.googleapis.com/fcm/send";
        using (HttpRequestMessage httpRequest = new HttpRequestMessage(HttpMethod.Post, fcmUrl))
        {
            httpRequest.Headers.Add("Authorization", "key = " + settings.ServerKey);
            if (!string.IsNullOrEmpty(settings.SenderId))
                httpRequest.Headers.Add("Sender", "id = " + settings.SenderId);


            httpRequest.Content = new StringContent(content, Encoding.UTF8, "application/json");

            using HttpResponseMessage response = await http.SendAsync(httpRequest);
            string text = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
                return (false, "Firebase notification error: " + text);

        }
        return (true, string.Empty);
    }

    private async Task<(bool response, string msg)> SendToFcmTopicV2(string title, string body, string topic)
    {
        var rootPath = Path.Combine(_environment.WebRootPath, "");
        var accessToken = await FirebaseAuth.GetAccessTokenAsync(rootPath);

        var message = new FcmRequest
        {
            message = new Message
            {
                topic = topic,
                notification = new Notification
                {
                    title = title,
                    body = body
                },
                data = new Application.ViewModels.CustomNotification.Data
                {
                    story_id = "story_12345"
                },
                android = new Android
                {
                    notification = new AndroidNotification
                    {
                        click_action = "TOP_STORY_ACTIVITY"
                    }
                },
                apns = new Apns
                {
                    payload = new Payload
                    {
                        aps = new Aps
                        {
                            category = "NEW_MESSAGE_CATEGORY"
                        }
                    }
                }
            }
        };
        var jsonMessage = JsonConvert.SerializeObject(message);
        var httpContent = new StringContent(jsonMessage, Encoding.UTF8, "application/json");

        using (var httpClient = new HttpClient())
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
            var response = await httpClient.PostAsync($"https://fcm.googleapis.com/v1/projects/{Config.FcmProjectName}/messages:send", httpContent);
            var responseContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine(responseContent);
            
            if (!response.IsSuccessStatusCode)
                return (false, "Firebase notification error: " + responseContent);

        }
        return (true, string.Empty);

    }
    

    private async Task AddLog(string errorMsg)
    {
        var currentUserId = _httpContextAccessor?.HttpContext?.User != null ? _userManage.GetUserId(_httpContextAccessor?.HttpContext?.User) ?? Config.AdminUserId : Config.AdminUserId;

        await _UoW.LogRepository.AddAsync(new Log()
        {
            ApplicationUserId = currentUserId,
            IpAddress = string.IsNullOrEmpty(_httpContextAccessor.HttpContext.Request.Headers["X-Forwarded-For"]) ? "0:0:0:1" :
                       _httpContextAccessor.HttpContext.Request.Headers["X-Forwarded-For"].ToString(),

            Action = "SendNotifications",
            Table = "Notifications Services",
            Details = $"Error in SendNotifications with {errorMsg}",
        });
    }

    private string TopicMapper(DeviceType device)
    {
        return device switch
        {
            DeviceType.IOS => "ios",
            DeviceType.Android => "android",
            DeviceType.WEB => "all",
        };
    }

}
