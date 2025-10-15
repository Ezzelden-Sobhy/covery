using Application.Service.Implementation.Base;
using Application.Service.Interface;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.NotificationHandlerVM;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Infrastructure;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class LogService : ServiceBase, ILogService
    {

        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public LogService(IMapper mapper, UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }


        public async Task<JqueryDataTablesPagedResults<LogViewModel>> GetLogs(JqueryDataTablesParameters table)
        {

            try
            {
                var searchTxt = table.Search.Value;
                return await _UoW.LogRepository
                    .GetDataTableProjectionAsync<LogViewModel>(
                    query: query => query.Where(e =>
               
                        (e.Table!.ToLower().Contains(searchTxt) ||
                        e.Details!.ToLower().Contains(searchTxt) ||
                        e.IpAddress!.ToLower().Contains(searchTxt) ||
                        e.User.UserInfo.FullName!.ToLower().Contains(searchTxt) ||
                        e.User.Email!.ToLower().Contains(searchTxt))
                    )
                    , table: table
                    , config: _mapper.ConfigurationProvider
                    );
            }
            catch (Exception e)
            {
            }
            return null;
        }
        public async Task AddLogAsync(LogAddViewModel logAddViewModel)
        {
            try
            {
                var remoteAddress = string.IsNullOrWhiteSpace(logAddViewModel.IpAddress) ? "" : logAddViewModel.IpAddress.Split(",")[0];
                var log = new Log()
                {
                    IpAddress = remoteAddress,
                    ApplicationUserId = logAddViewModel.ApplicationUserId,
                    Action = logAddViewModel.Action,
                    Details = logAddViewModel.Details,
                    Table = logAddViewModel.Table,
                    CreatedOnUtc = Extantion.AddUtcTime(),
                    UpdatedOnUtc = Extantion.AddUtcTime(),
                    DisplayOrder = 10,
                    Hidden = false
                };
                await _UoW.LogRepository.AddAsync(log);
                await _UoW.SaveChangesAsync(isTransaction: false);
            }
            catch (Exception ex)
            {
            }
        }
        public async Task<SQSNotification?> AddSQSLogAsync(SQSNotification sQSNotification)
        {
            try
            {
                var sqs = new SQSNotification()
                {
                    OperationType = sQSNotification.OperationType,
                    Status = sQSNotification.Status,
                    Note = sQSNotification.Note,
                    CreatedOnUtc = Extantion.AddUtcTime()
                };
                await _UoW.SQSNotificationRepository.AddAsync(sqs);
                await _UoW.SaveChangesAsync(isTransaction: false);
                return sqs;
            }
            catch
            { }
            return null;
        }

        public async Task<JqueryDataTablesPagedResults<SQSNotificationsTableVM>> GetSQSLogs(JqueryDataTablesParameters table)
        {
            try
            {
                return await _UoW.SQSNotificationRepository
                    .GetDataTableProjectionAsync<SQSNotificationsTableVM>(
                        query: query => query,
                        table: table,
                        config: _mapper.ConfigurationProvider
                    );
            }
            catch (Exception e)
            {
                // Log exception here if necessary
                return null;
            }
        }

    }
}
