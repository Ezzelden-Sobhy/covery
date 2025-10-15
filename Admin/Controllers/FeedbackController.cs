using Admin.Controllers.Base;
using Application.Service.Implementation;
using Application.Service.Interface;
using Domain.Models;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.ActionResults;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Admin.Controllers;

[RequiredRoles(new string[] { "Admin", "Editor" })]
public class FeedbackController : LoggedControllerBase
{
    private readonly IFeedbackService _feedbackService;
    public FeedbackController(IFeedbackService feedbackService)
    {
        _feedbackService = feedbackService;
    }
    public async Task<IActionResult> Index()
    {
        return View(new FeedbackDataTable());
    }

    [HttpPost]
    public async Task<IActionResult> LoadTable([FromBody] JqueryDataTablesParameters param)
    {
        try
        {
            HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
            var results = await _feedbackService.GetFeedbackDataTableAsync(param);

            return new JsonResult(new JqueryDataTablesResult<FeedbackDataTable>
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

        var feedbacks = await _feedbackService.GetFeedbackDataTableAsync(JsonConvert.DeserializeObject<JqueryDataTablesParameters>(param));

        return new JqueryDataTablesExcelResult<FeedbackDataTable>(feedbacks.Items, "feedbacks", "feedbacks");
    }
}
