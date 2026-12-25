using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pustok.Data;
using Pustok.Models;

namespace Pustok.Areas.Manage.Controllers;

[Area("Manage")]
public class SettingController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var settings = await context.Settings.ToListAsync();

        return View(settings);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Settings model)
    {
        if (await context.Settings.AnyAsync(x => x.Key == model.Key))
        {
            ModelState.AddModelError("Key", "Bu açar artıq mövcuddur.");
        }

        if (!ModelState.IsValid)
            return View(model);

        context.Settings.Add(model);
        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string key)
    {
        var setting = await context.Settings.FindAsync(key);

        if (setting == null)
            return NotFound();

        return View(setting);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Settings model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var setting = await context.Settings.FindAsync(model.Key);

        if (setting == null)
            return NotFound();

        setting.Value = model.Value;

        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(string key)
    {
        var setting = await context.Settings.FindAsync(key);

        if (setting == null)
            return NotFound();

        return View(setting);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string key)
    {
        var setting = await context.Settings.FindAsync(key);

        if (setting == null)
            return NotFound();

        context.Settings.Remove(setting);

        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

}