using Application.Service.Interface;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Spark.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ErrorMessagesController : Controller
    {
        public IErrorMessageService _ErrorMessageService;

        public ErrorMessagesController(IErrorMessageService ErrorMessageService)
        {
            _ErrorMessageService = ErrorMessageService;
        }

        // GET: ErrorMessageController
        public async Task<ActionResult> Index()
        {

            return View(await _ErrorMessageService.GetErrorMessagesAsync());
        }

    


        // GET: ErrorMessageController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ErrorMessageController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(ErrorMessage ErrorMessage)
        {

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _ErrorMessageService.AddErrorMessageAsync(ErrorMessage);
                    if (!result)
                    {
                        throw new Exception();
                    }
                    return RedirectToAction(nameof(Index));
                }
                catch(Exception)
                {
                    return NotFound();
                }

            }


            return View(ErrorMessage);

        }

        // GET: ErrorMessageController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var ErrorMessage = await _ErrorMessageService.GetErrorMessageAsync(id);
            if (ErrorMessage == null)
            {
                return NotFound();

            }
            return View(ErrorMessage);
        }

        // POST: ErrorMessageController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, ErrorMessage ErrorMessage)
        {
            if (id != ErrorMessage.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _ErrorMessageService.UpdateErrorMessageAsync(ErrorMessage);
                    if (!result)
                    {
                        throw new  DbUpdateConcurrencyException();
                    }

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    return NotFound();
                }
            }


            return View(ErrorMessage);
        }



        public async Task<JsonResult> JsonDelete(int? id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var result = await _ErrorMessageService.DeleteErrorMessageAsync((int)id);
            if (result)
            {
                return Json("Removed");
            }
            return Json("Failed");
        }


    }
}