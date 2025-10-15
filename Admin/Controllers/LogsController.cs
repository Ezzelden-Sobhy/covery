using Admin.Controllers.Base;
using Application.Service.Interface;
using Domain.Models;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.ActionResults;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin"})]
    public class LogsController : LoggedControllerBase
    {
        private readonly ILogService _logService;
   

        public LogsController( ILogService logService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext)
            : base(logService, mediator, httpContext, userManager) 
        {
            _logService = logService;
        }

        
        public IActionResult Index()
        {
            return View(new LogViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody] JqueryDataTablesParameters param)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _logService.GetLogs(param);

                return new JsonResult(new JqueryDataTablesResult<LogViewModel>
                {
                    Draw = param.Draw,
                    Data = results.Items,
                    RecordsFiltered = results.TotalSize,
                    RecordsTotal = results.TotalSize
                });
            }
            catch (Exception e)
            {
                Console.Write(e.Message);
                return new JsonResult(new { error = "Internal Server Error" });
            }
        }
        

        public async Task<IActionResult> Excel()
        {

            var param = HttpContext.Session.GetString(nameof(JqueryDataTablesParameters));

            var Logs = await _logService.GetLogs(JsonConvert.DeserializeObject<JqueryDataTablesParameters>(param));

            return new JqueryDataTablesExcelResult<LogViewModel>(Logs.Items, "logs", "logs");
        }







        public IActionResult SQS()
        {
            return View(new SQSNotificationsTableVM());
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> SQSTable([FromBody] JqueryDataTablesParameters param)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _logService.GetSQSLogs(param);

                return new JsonResult(new JqueryDataTablesResult<SQSNotificationsTableVM>
                {
                    Draw = param.Draw,
                    Data = results.Items,
                    RecordsFiltered = results.TotalSize,
                    RecordsTotal = results.TotalSize
                });
            }
            catch (Exception e)
            {
                Console.Write(e.Message);
                return new JsonResult(new { error = "Internal Server Error" });
            }
        }



    }
}
