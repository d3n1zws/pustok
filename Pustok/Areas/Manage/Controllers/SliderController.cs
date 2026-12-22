using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pustok.Areas.Manage.Dtos.SliderDto;
using Pustok.Data;
using Pustok.Models;

namespace Pustok.Areas.Manage.Controllers;

[Area("Manage")]
[Authorize]
public class SliderController(ApplicationDbContext context, IWebHostEnvironment environment) : Controller
{
    private const long MaxImageSize = 2 * 1024 * 1024;
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".gif", ".webp"];
    private static readonly string[] AllowedContentTypes = ["image/jpeg", "image/png", "image/gif", "image/webp"];

    public async Task<IActionResult> Index()
    {
        var sliders = await context.Sliders
            .AsNoTracking()
            .OrderBy(slider => slider.Order)
            .ToListAsync();

        return View(sliders);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SliderCreateDto sliderDto)
    {
        var image = sliderDto.SliderImage;

        if (!ValidateImage(image, required: true))
            return View(sliderDto);

        var imagePath = await SaveImageAsync(image!);

        try
        {
            context.Sliders.Add(new Slider
            {
                SliderImage = imagePath,
                Title = sliderDto.Title,
                Description = sliderDto.Description,
                ButtonUrl = sliderDto.ButtonUrl,
                ButtonText = sliderDto.ButtonText,
                Order = sliderDto.Order
            });

            await context.SaveChangesAsync();
        }
        catch
        {
            DeleteImage(imagePath);
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Detail(Guid id)
    {
        var slider = await context.Sliders
            .AsNoTracking()
            .FirstOrDefaultAsync(slider => slider.Id == id);

        return slider is null ? NotFound() : View(slider);
    }

    public async Task<IActionResult> Update(Guid id)
    {
        var slider = await context.Sliders
            .AsNoTracking()
            .FirstOrDefaultAsync(slider => slider.Id == id);

        if (slider is null)
            return NotFound();

        return View(new SliderUpdateDto
        {
            Id = slider.Id,
            CurrentImage = slider.SliderImage,
            Title = slider.Title,
            Description = slider.Description,
            ButtonUrl = slider.ButtonUrl,
            ButtonText = slider.ButtonText,
            Order = slider.Order
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(SliderUpdateDto sliderDto)
    {
        var slider = await context.Sliders.FirstOrDefaultAsync(slider => slider.Id == sliderDto.Id);

        if (slider is null)
            return NotFound();

        if (!ValidateImage(sliderDto.SliderImage, required: false))
            return View(sliderDto);

        var oldImagePath = slider.SliderImage;
        var newImagePath = oldImagePath;

        if (sliderDto.SliderImage is not null)
            newImagePath = await SaveImageAsync(sliderDto.SliderImage);

        try
        {
            slider.SliderImage = newImagePath;
            slider.Title = sliderDto.Title;
            slider.Description = sliderDto.Description;
            slider.ButtonUrl = sliderDto.ButtonUrl;
            slider.ButtonText = sliderDto.ButtonText;
            slider.Order = sliderDto.Order;

            await context.SaveChangesAsync();

            if (newImagePath != oldImagePath)
                DeleteImage(oldImagePath);
        }
        catch
        {
            if (newImagePath != oldImagePath)
                DeleteImage(newImagePath);

            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var slider = await context.Sliders
            .AsNoTracking()
            .FirstOrDefaultAsync(slider => slider.Id == id);

        return slider is null ? NotFound() : View(slider);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var slider = await context.Sliders.FirstOrDefaultAsync(slider => slider.Id == id);

        if (slider is null)
            return NotFound();

        context.Sliders.Remove(slider);
        await context.SaveChangesAsync();
        DeleteImage(slider.SliderImage);

        return RedirectToAction(nameof(Index));
    }

    private bool ValidateImage(IFormFile? image, bool required)
    {
        if (image is null || image.Length == 0)
        {
            if (required)
                ModelState.AddModelError(nameof(SliderCreateDto.SliderImage), "Slider image is required.");

            return !required;
        }

        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
        var contentType = image.ContentType.ToLowerInvariant();

        if (image.Length > MaxImageSize)
            ModelState.AddModelError(nameof(SliderCreateDto.SliderImage), "Image size cannot be greater than 2 MB.");

        if (!AllowedExtensions.Contains(extension) || !AllowedContentTypes.Contains(contentType))
        {
            ModelState.AddModelError(nameof(SliderCreateDto.SliderImage), "Only JPG, JPEG, PNG, GIF, and WEBP image files are allowed.");
        }

        return ModelState.IsValid;
    }

    private async Task<string> SaveImageAsync(IFormFile image)
    {
        var uploadDirectory = Path.Combine(environment.WebRootPath, "image", "sliders");
        Directory.CreateDirectory(uploadDirectory);

        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(uploadDirectory, fileName);

        await using var stream = new FileStream(filePath, FileMode.CreateNew);
        await image.CopyToAsync(stream);

        return $"/image/sliders/{fileName}";
    }

    private void DeleteImage(string imagePath)
    {
        if (!imagePath.StartsWith("/image/sliders/", StringComparison.OrdinalIgnoreCase))
            return;

        var fileName = Path.GetFileName(imagePath);
        if (string.IsNullOrWhiteSpace(fileName))
            return;

        var uploadDirectory = Path.Combine(environment.WebRootPath, "image", "sliders");
        var filePath = Path.Combine(uploadDirectory, fileName);

        if (System.IO.File.Exists(filePath))
            System.IO.File.Delete(filePath);
    }
}
