using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.CustomNotification;
using Data.Service;
using Domain.Models.ManageUser;
using IoC.Services.Middleware;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Admin.Controllers;

[RequiredRoles(new string[] { "Admin", "Editor" })]
public class CustomNotificationsController : LoggedControllerBase
{

    private readonly ICustomNotificationService _customNotificationService;

    public CustomNotificationsController(ICustomNotificationService customNotificationService)
    {
        _customNotificationService = customNotificationService;
    }

    public async Task<IActionResult> Index()
    {
        var customNotifications = await _customNotificationService.GetCustomNotificationsAsync();

        return View(customNotifications);

    }

    public async Task<IActionResult> Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> Create(CustomNotificationVM customNotificationVM)
    {

        if (ModelState.IsValid)
        {

            var result = await _customNotificationService.AddCustomNotificationkAsync(customNotificationVM);
            if (result)
                return RedirectToAction(nameof(Index));
        }
        return View(customNotificationVM);
    }

    // GET: FacilityController/Edit/5
    public async Task<ActionResult> Edit(int id)
    {
        if (id == 0)
            return NotFound();


        var customNotificationVM = await _customNotificationService.GetCustomNotificationAsync(id);
        if (customNotificationVM == null)
            return NotFound();

        return View(customNotificationVM);
    }

    // POST: FacilityController/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> Edit(int id, CustomNotificationVM customNotificationVM)
    {
        if (id != customNotificationVM.Id)
            return NotFound();


        if (ModelState.IsValid)
        {
            try
            {
                var result = await _customNotificationService.UpdateCustomNotificationAsync(customNotificationVM);
                if (result)
                    return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!(await _customNotificationService.CustomNotificationAnyAsync(id)))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
        }

        return View(customNotificationVM);
    }
    [HttpPost]
    public async Task<IActionResult> SendNotification(int id)
    {
        if (id == 0)
            return NotFound();

        var result = await _customNotificationService.SendNotification(id);
        if (result)
            return Json(new { success = true, message = "The notification has been sent successfully" });

        return Json(new { success = false, message = "There was an error sending the notification" });

    }

    public async Task<JsonResult> JsonDelete(int? id)
    {
        if (id == null)
            return Json("Failed");


        var result = await _customNotificationService.DeleteCustomNotificationAsync((int)id);
        if (result)
            return Json("Removed");

        return Json("Failed");
    }

}
