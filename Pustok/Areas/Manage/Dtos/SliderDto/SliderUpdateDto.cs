using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Pustok.Areas.Manage.Dtos.SliderDto;

public class SliderUpdateDto
{
    public Guid Id { get; set; }
    public string CurrentImage { get; set; } = string.Empty;
    public IFormFile? SliderImage { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(255, ErrorMessage = "Title must be less than 255 characters")]
    [RegularExpression(@"^[a-zA-Z0-9_\-\.\s]+$", ErrorMessage = "Title can only contain letters, numbers, spaces, underscores, hyphens, and periods")]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
    public string ButtonUrl { get; set; } = string.Empty;
    public string ButtonText { get; set; } = string.Empty;
    public int Order { get; set; }
}
