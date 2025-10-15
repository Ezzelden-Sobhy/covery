using Application.Service.Interface;
using Application.ViewModels.AccountViewModels;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Order;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation;

public class GuestUserService : IGuestUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly UnitOfWork _UoW;
    private readonly ICartService _cartService;

    public GuestUserService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IHttpContextAccessor httpContextAccessor,
        UnitOfWork uoW,
        ICartService cartService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _httpContextAccessor = httpContextAccessor;
        _UoW = uoW;
        _cartService = cartService;
    }

    public async Task LinkGuestDataToUserAsync(string userId, string identifier, VerificationMethod verificationMethod)
    {
        if (string.IsNullOrWhiteSpace(identifier)) return;

        ApplicationUser? guestUser = null;

        // Find guest user based on verification method
        if (verificationMethod == VerificationMethod.Mobile)
        {
            guestUser = await _userManager.Users
                .Include(u => u.UserInfo)
                .Include(u => u.UserAddresses)
                .FirstOrDefaultAsync(u => u.UserAddresses.Any(a => a.MobileNumber == identifier) ||
                                       (u.UserInfo != null && u.UserInfo.Mobile == identifier && !u.Deleted));
        }
        else if (verificationMethod == VerificationMethod.Email)
        {
            guestUser = await _userManager.Users
                .Include(u => u.UserInfo)
                .Include(u => u.UserAddresses)
                .FirstOrDefaultAsync(u => !u.Deleted && u.Id != userId && (u.Email == identifier ||
                                       u.UserAddresses.Any(a => a.Email == identifier)));
        }

        if (guestUser == null) return;

        // 1. Link Orders based on verification method
        List<Order> guestOrders;
        if (verificationMethod == VerificationMethod.Mobile)
        {
            guestOrders = await _UoW.OrderRepository.GetQuery()
                .Include(o => o.OrderTransactions)
                .Where(o => o.GuestMobile == identifier && o.CreatedById != userId && !o.Deleted)
                .ToListAsync();
        }
        else
        {
            guestOrders = await _UoW.OrderRepository.GetQuery()
                .Include(o => o.OrderTransactions)
                .Where(o => o.Email == identifier && o.CreatedById != userId && !o.Deleted)
                .ToListAsync();
        }

        foreach (var order in guestOrders)
        {
            order.CreatedById = userId;
            order.OrderTransactions.ToList().ForEach(ot => ot.UserId = userId);
        }
        _UoW.OrderRepository.UpdateRange(guestOrders);

        // 2. Link Addresses based on verification method
        List<UserAddress> addressesToLink;
        if (verificationMethod == VerificationMethod.Mobile)
        {
            addressesToLink = guestUser.UserAddresses.Where(a => a.MobileNumber == identifier && !a.Deleted).ToList();
        }
        else
        {
            addressesToLink = guestUser.UserAddresses.Where(a => a.Email == identifier && !a.Deleted).ToList();
        }

        foreach (var address in addressesToLink)
        {
            address.UserId = userId;
        }

        // 3. Link Cart
        //var guestCart = await _cartService.GetCartByUserIdAsync(guestUser.Id);
        //if (guestCart != null)
        //{
        //    var userCart = await _cartService.GetCartByUserIdAsync(userId);
        //    if (userCart == null)
        //    {
        //        // Assign guest cart to user
        //        guestCart.UserId = userId;
        //        _UoW.CartRepository.Update(guestCart);
        //    }
        //    else
        //    {
        //        // Merge items
        //        foreach (var item in guestCart.CartItems)
        //        {
        //            var existing = userCart.CartItems.FirstOrDefault(i => i.ProductId == item.ProductId);
        //            if (existing != null)
        //                existing.Quantity += item.Quantity;
        //            else
        //                userCart.CartItems.Add(item);
        //        }
        //        _UoW.CartRepository.Update(userCart);
        //        _UoW.CartRepository.Delete(guestCart);
        //    }
        //}

        // Mark guest user as deleted
        guestUser.Deleted = true;
        guestUser.Active = false;

        await _UoW.SaveChangesAsync(isTransaction: false);

        if (_httpContextAccessor.HttpContext != null)
        {
            const string cookieName = "_GId";
            if (_httpContextAccessor.HttpContext.Request.Cookies.ContainsKey(cookieName))
            {
                _httpContextAccessor.HttpContext.Response.Cookies.Delete(cookieName);
            }
        }
    }
    public async Task LinkGuestDataToUserAsync(string userId, string mobile)
    {
        if (string.IsNullOrWhiteSpace(mobile)) return;

        // Find guest user by mobile (via Order or Address)
        var guestUser = await _userManager.Users
            .Include(u => u.UserInfo)
            .Include(u => u.UserAddresses)
            .FirstOrDefaultAsync(u => u.Id != userId && u.UserAddresses.Any(a => a.MobileNumber == mobile));

        if (guestUser == null) return;

        // 1. Link Orders
        var guestOrders = await _UoW.OrderRepository.GetQuery()
            .Include(o => o.OrderTransactions)
            .Where(o => o.GuestMobile == mobile && o.CreatedById != userId)
            .ToListAsync();

        foreach (var o in guestOrders)
        {
            o.CreatedById = userId;
            o.OrderTransactions.ToList().ForEach(ot => ot.UserId = userId);
        }
        _UoW.OrderRepository.UpdateRange(guestOrders);

        // 2. Link Addresses
        foreach (var address in guestUser.UserAddresses.Where(a => a.MobileNumber == mobile))
        {
            address.UserId = userId;
        }

        // 3. Link Cart
        //var guestCart = await _cartService.GetCartByUserIdAsync(guestUser.Id);
        //if (guestCart != null)
        //{
        //    var userCart = await _cartService.GetCartByUserIdAsync(userId);
        //    if (userCart == null)
        //    {
        //        // Assign guest cart to user
        //        guestCart.UserId = userId;
        //        _UoW.CartRepository.Update(guestCart);
        //    }
        //    else
        //    {
        //        // Merge items
        //        foreach (var item in guestCart.CartItems)
        //        {
        //            var existing = userCart.CartItems.FirstOrDefault(i => i.ProductId == item.ProductId);
        //            if (existing != null)
        //                existing.Quantity += item.Quantity;
        //            else
        //                userCart.CartItems.Add(item);
        //        }
        //        _UoW.CartRepository.Update(userCart);
        //        _UoW.CartRepository.Delete(guestCart);
        //    }
        //}

        guestUser.Deleted = true;
        guestUser.Active = false;


        await _UoW.SaveChangesAsync(isTransaction: false);


        if (_httpContextAccessor.HttpContext != null)
        {
            const string cookieName = "_GId";
            if (_httpContextAccessor.HttpContext.Request.Cookies.ContainsKey(cookieName))
            {
                _httpContextAccessor.HttpContext.Response.Cookies.Delete(cookieName);
            }
        }
    }

}