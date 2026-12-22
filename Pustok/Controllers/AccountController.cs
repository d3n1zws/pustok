using Microsoft.AspNetCore.Mvc;

namespace Pustok.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
