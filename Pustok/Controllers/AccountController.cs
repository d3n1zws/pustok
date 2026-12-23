using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Pustok.Data;
using Pustok.Models;
using Pustok.ViewModels;

namespace Pustok.Controllers;

public class AccountController(
    ApplicationDbContext context,
    UserManager<AppUser> userManager,
    RoleManager<IdentityRole> roleManager,
    SignInManager<AppUser> signInManager) : Controller
{
    public IActionResult Register()
    {
        return View();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(UserRegisterVm model)
    {
        if (!ModelState.IsValid)
            return View(model);
        var exsistingUser = userManager.FindByEmailAsync(model.Email).Result;
        if (exsistingUser != null)
        {
            ModelState.AddModelError("", "A user with this email already exists.");
            return View(model);
        }
        AppUser newUser = new AppUser
        {
            FullName = model.FullName,
            UserName = model.UserName,
            Email = model.Email
        };
        var result = userManager.CreateAsync(newUser, model.Password).Result;
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(model);
        }
        await userManager.AddToRoleAsync(newUser, "Member");
        return View("Login", "Account");
    }
    public IActionResult Login()
    {
        return View();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(UserLoginVm model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
            return View(model);
        var user = await userManager.FindByEmailAsync(model.UserNameOrEmail);
        if (user == null)
        {
            user = await userManager.FindByNameAsync(model.UserNameOrEmail);
            if (user == null)
            {
                ModelState.AddModelError("", "Invalid login attempt.");
                return View(model);
            }
        }
        var result = await signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, false);
        if (!result.Succeeded)
        {
            ModelState.AddModelError("", "Invalid login attempt.");
            return View(model);
        }
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        return RedirectToAction("Index", "Home");
    }
    [Authorize(Roles = "Member")]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}
