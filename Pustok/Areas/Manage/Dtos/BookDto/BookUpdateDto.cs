using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Pustok.Areas.Manage.Dtos.BookDto;

public class BookUpdateDto
{
    [Required]
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [StringLength(200, ErrorMessage = "Name must be less than 200 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    [StringLength(2000, ErrorMessage = "Description must be less than 2000 characters")]
    public string Description { get; set; } = string.Empty;

    [Range(0, 100, ErrorMessage = "Discount must be between 0 and 100")]
    public decimal DiscountPercent { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Price cannot be negative")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Code is required")]
    [StringLength(50, ErrorMessage = "Code must be less than 50 characters")]
    public string Code { get; set; } = string.Empty;

    public bool InStock { get; set; }
    public bool InFeatured { get; set; }
    public bool IsNew { get; set; }

    public string CurrentMainImageUrl { get; set; } = string.Empty;
    public string CurrentHoverImageUrl { get; set; } = string.Empty;
    public IFormFile? MainImage { get; set; }
    public IFormFile? HoverImage { get; set; }
    public List<IFormFile> AdditionalImages { get; set; } = [];

    [Required(ErrorMessage = "Author is required")]
    public Guid AuthorId { get; set; }

    public List<Guid> TagIds { get; set; } = [];
}
