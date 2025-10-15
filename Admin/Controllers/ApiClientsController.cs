using Admin.Controllers.Base;
using Application.Service.Interface;
using Domain.Models;
using IoC.Services.Middleware;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin" })]
    public class APIClientsController : LoggedControllerBase
    {
        private readonly IApiClientService _apiClientService;
   

        public APIClientsController(IApiClientService apiClientService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext)
            : base(apiClientService, mediator, httpContext, userManager) 
        {
            _apiClientService = apiClientService;
        }
     

        // GET: ApiClientController
        public async Task<ActionResult> Index()
        {

            return View(await _apiClientService.GetAllAsync());
        }


        // GET: ApiClientController/Create
        public async Task<IActionResult> Create()
        {
            return View();
        }

        // POST: ApiClientController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(ApiClient ApiClient)
        {

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _apiClientService.AddAsync(ApiClient);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }

            }


            return View(ApiClient);

        }

        // GET: ApiClientController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var ApiClient = await _apiClientService.GetApiClientAsync(id);
            if (ApiClient == null)
            {
                return NotFound();

            }
            return View(ApiClient);
        }

        // POST: ApiClientController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, ApiClient ApiClient)
        {
            if (id != ApiClient.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _apiClientService.UpdateAsync(ApiClient);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsApiClientExist(ApiClient.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            return View(ApiClient);
        }

       
        public async Task<JsonResult> JsonDelete(int? id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var result = await _apiClientService.DeleteAsync((int)id);
            if (result)
            {
               
              
                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsApiClientExist(int id)
        {
            return await _apiClientService.AnyAsync(id);
        }
    }
}
