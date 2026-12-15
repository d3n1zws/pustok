using Microsoft.EntityFrameworkCore;
using Pustok.Models;

namespace Pustok.Data;

public static class SliderDataInitializer
{
    public static async Task InitializeAsync(ApplicationDbContext context)
    {
        if (await context.Sliders.AnyAsync())
            return;

        context.Sliders.AddRange(
            new Slider
            {
                SliderImage = "/image/bg-images/home-slider-2-ai.png",
                Title = "H.G. Wells De Vengeance",
                Description = "Cover Up Front Of Books and Leave Summary",
                ButtonUrl = "shop-grid.html",
                ButtonText = "$78.09 - Order Now!",
                Order = 1
            },
            new Slider
            {
                SliderImage = "/image/bg-images/home-slider-1-ai.png",
                Title = "J.D. Kurtness De Vengeance",
                Description = "Cover Up Front Of Books and Leave Summary",
                ButtonUrl = "shop-grid.html",
                ButtonText = "$78.09 - Learn More",
                Order = 2
            });

        await context.SaveChangesAsync();
    }
}
