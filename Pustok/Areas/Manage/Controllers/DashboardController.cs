using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pustok.Data;
using Pustok.Areas.Manage.ViewModels;

namespace Pustok.Areas.Manage.Controllers;

[Area("Manage")]
[Authorize(Roles = "Admin")]
public class DashboardController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var model = new DashboardViewModel
        {
            BookCount = await context.Books.CountAsync(),

            AuthorCount = await context.Authors.CountAsync(),

            SliderCount = await context.Sliders.CountAsync(),

            NewBookCount = await context.Books
                .CountAsync(x => x.IsNew),

            InStockCount = await context.Books
                .CountAsync(x => x.InStock),

            FeaturedCount = await context.Books
                .CountAsync(x => x.InFeatured),

            Books = await context.Books
                .Include(x => x.Author)
                .Take(5)
                .ToListAsync(),

            Authors = await context.Authors
                .Include(x => x.Books)
                .ToListAsync(),

            Sliders = await context.Sliders
                .OrderBy(x => x.Order)
                .ToListAsync()
        };

        return View(model);
    }
}