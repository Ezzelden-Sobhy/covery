using Application.Service.Interface.Base;
using Domain.Models;
using Domain.Models.NotificationHandlerVM;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;

namespace Application.Service.Interface
{
    public interface ILogService : IService
    {
        Task<JqueryDataTablesPagedResults<LogViewModel>> GetLogs(JqueryDataTablesParameters table);
        Task AddLogAsync(LogAddViewModel logAddViewModel);

        public  Task<SQSNotification?> AddSQSLogAsync(SQSNotification sQSNotification);

        public Task<JqueryDataTablesPagedResults<SQSNotificationsTableVM>> GetSQSLogs(JqueryDataTablesParameters table);

    }
}
