using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.Service.Interface.Cache;
using Domain.Models;
using IoC.Services.Middleware;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin", "Editor" })]
    public class ConfigurationsController : LoggedControllerBase
    {
        private readonly IConfigurationService _configurationRepository;
        private readonly ICacheService _cache;


        public ConfigurationsController(IConfigurationService configurationService, IMediator mediator,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, ICacheService cache)
            : base(configurationService, mediator, httpContext, userManager)
        {
            _configurationRepository = configurationService;
            _cache = cache;
        }


        // GET: ConfigurationController
        public async Task<ActionResult> Index()
        {
            var configuration = await _configurationRepository.GetFirstConfigurationAsync();
            var id = configuration?.Id;
            if (id != null && id != 0)
            {
                return RedirectToAction(nameof(Edit), new { id = id });
            }

            return RedirectToAction(nameof(Create));
        }


        // GET: ConfigurationController/Create
        public IActionResult ClearMemoryCache()
        {
            _cache.ClearMemoryCache();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }

        // POST: ConfigurationController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Configuration Configuration)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _configurationRepository.AddAsync(Configuration);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }
            }


            return View(Configuration);
        }

        // GET: ConfigurationController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var Configuration = await _configurationRepository.GetConfigurationAsync(id);
            if (Configuration == null)
            {
                return NotFound();
            }

            return View(Configuration);
        }

        // POST: ConfigurationController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Configuration Configuration)
        {
            if (id != Configuration.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _configurationRepository.UpdateAsync(Configuration);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsConfigurationExist(Configuration.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            return View(Configuration);
        }


        public async Task<JsonResult> JsonDelete(int? id)
        {
            if (id == null)
            {
                return Json("Failed");
            }

            var result = await _configurationRepository.DeleteAsync((int)id);
            if (result)
            {
                return Json("Removed");
            }

            return Json("Failed");
        }

        public async Task<bool> IsConfigurationExist(int id)
        {
            return await _configurationRepository.AnyAsync(id);
        }
    }
}