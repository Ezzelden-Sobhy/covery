using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Domain.Models;
using Domain.Models.ManageUser;
using IoC.Services.Middleware;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin", "Editor" })]
    public class SubscribersController : LoggedControllerBase
    {
        private readonly ISubscriberService      _subscriberService;

        public SubscribersController(ISubscriberService  subscriberService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext )
            : base(subscriberService, mediator, httpContext, userManager)
                {
            _subscriberService = subscriberService;
                }


        public async Task<ActionResult> Index()
        {
            var result = await _subscriberService.GetAllAsync();
            return View(result);
        }


    }
}
