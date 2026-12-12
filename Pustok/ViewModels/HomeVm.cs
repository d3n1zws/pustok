using Pustok.Models;

namespace Pustok.ViewModels;

public class HomeVm
{
    public List<Book> FeaturedBooks { get; set; } = new();
    public List<Book> NewBooks { get; set; } = new();
    public List<Book> DiscountedBooks { get; set; } = new();
}
