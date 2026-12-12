namespace Pustok.Models;

public class BookImage : BaseEntity
{
    public Guid BookId { get; set; }
    public Guid ImageId { get; set; }
    public Book Book { get; set; } = null!;
    public Image Image { get; set; } = null!;
}
