using Pustok.Models;

namespace Pustok.Areas.Manage.ViewModels;

public class DashboardViewModel
{
    public int BookCount { get; set; }
    public int AuthorCount { get; set; }
    public int SliderCount { get; set; }
    public int NewBookCount { get; set; }

    public int InStockCount { get; set; }
    public int FeaturedCount { get; set; }

    public List<Book> Books { get; set; } = new();
    public List<Author> Authors { get; set; } = new();
    public List<Slider> Sliders { get; set; } = new();
}