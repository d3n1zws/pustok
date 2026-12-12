namespace Pustok.Models;

public class BookTags : BaseEntity
{
    public Guid BookId { get; set; }
    public Guid TagId { get; set; }
    public Book Book { get; set; } = null!;
    public Tag Tag { get; set; } = null!;
}
