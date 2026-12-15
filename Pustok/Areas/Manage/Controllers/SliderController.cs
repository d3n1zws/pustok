using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pustok.Data;

namespace Pustok.Areas.Manage.Controllers;

[Area("Manage")]
public class SliderController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var sliders = await context.Sliders
            .AsNoTracking()
            .OrderBy(slider => slider.Order)
            .ToListAsync();

        return View(sliders);
    }
}
