using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Pustok.Areas.Manage.Dtos.AdminDtos;
using Pustok.Areas.Manage.ViewModels;
using Pustok.Models;

namespace Pustok.Areas.Manage.Controllers;

[Area("Manage")]
[AllowAnonymous]
public class AccountController(
    SignInManager<AppUser> signInManager,
    RoleManager<IdentityRole> roleManager, UserManager<AppUser> userManager) : Controller
{
    public async Task<IActionResult> CreateRoles()
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
        await roleManager.CreateAsync(new IdentityRole("Member"));
        return Content("Roles Created");
    }
    public async Task<IActionResult> CreateAdmin()
    {
        AppUser admin = new AppUser
        {
            UserName = "Admiin",
            Email = "Admiin@example.com",
            FullName = "Admin Useer"
        };
        var result = await userManager.CreateAsync(admin, "Admin123!");
        if (!result.Succeeded)
        {
            return Json(result.Errors.Select(e => e.Description));
        }
        return Content("Admin Created");
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View(new LoginVm());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(AdminLoginDto loginDto, string? returnUrl = null)
    {
        var user = await userManager.FindByEmailAsync(loginDto.Email);

        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "User not found.");

            return View(new LoginVm
            {
                LoginDto = loginDto
            });
        }

        var result = await signInManager.PasswordSignInAsync(
            user,
            loginDto.Password,
            loginDto.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction("Index", "Dashboard", new { area = "Manage" });
        }

        var errorMessage = result.IsLockedOut
            ? "Your account is locked. Please try again later."
            : "Invalid email or password.";

        ModelState.AddModelError(string.Empty, errorMessage);
        return View(new LoginVm { LoginDto = loginDto, ErrorMessage = errorMessage });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }
}
