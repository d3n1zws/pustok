namespace Pustok.Models;

public class Tag : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public ICollection<BookTags> BookTags { get; set; } = new List<BookTags>();
}
