namespace Pustok.Models;

public class Book : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal DiscountPercent { get; set; }
    public decimal Price { get; set; }
    public string Code { get; set; } = string.Empty;
    public bool InStock { get; set; }
    public bool InFeatured { get; set; }
    public bool IsNew { get; set; }
    public string MainImageUrl { get; set; } = string.Empty;
    public string HoverImageUrl { get; set; } = string.Empty;

    public ICollection<BookTags> BookTags { get; set; } = new List<BookTags>();
    public ICollection<BookImage> BookImages { get; set; } = new List<BookImage>();
    public Guid AuthorId { get; set; }
    public Author Author { get; set; } = null!;
}
