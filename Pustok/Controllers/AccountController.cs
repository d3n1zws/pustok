using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Pustok.Data;
using Pustok.Models;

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
    public IActionResult Register(string s)
    {
        return View();
    }
}
