namespace Pustok.Models;

public class Image : BaseEntity
{
    public string ImageUrl { get; set; } = string.Empty;

    public ICollection<BookImage> BookImages { get; set; } = new List<BookImage>();
}
