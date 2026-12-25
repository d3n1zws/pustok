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
            UserName = "Deniz",
            Email = "Deniz@example.com",
            FullName = "Deniz Deniz"
        };

        var result = await userManager.CreateAsync(admin, "Deniz123!");

        if (!result.Succeeded)
            return Json(result.Errors.Select(e => e.Description));

        var roleResult = await userManager.AddToRoleAsync(admin, "Admin");

        if (!roleResult.Succeeded)
            return Json(roleResult.Errors.Select(e => e.Description));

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
    public async Task<IActionResult> Login(LoginVm model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await userManager.FindByEmailAsync(model.LoginDto.Email);

        if (user == null)
        {
            model.ErrorMessage = "User not found.";
            return View(model);
        }

        if (!await userManager.IsInRoleAsync(user, "Admin"))
        {
            model.ErrorMessage = "You are not an admin.";
            return View(model);
        }

        var result = await signInManager.PasswordSignInAsync(
            user,
            model.LoginDto.Password,
            model.LoginDto.RememberMe,
            lockoutOnFailure: true
        );

        if (result.Succeeded)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction("Index", "Dashboard", new { area = "Manage" });
        }

        model.ErrorMessage = result.IsLockedOut
            ? "Your account is locked. Please try again later."
            : "Invalid email or password.";

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }
}