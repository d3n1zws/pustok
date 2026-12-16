using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Pustok.Areas.Manage.Dtos.SliderDto
{
    public class SliderCreateDto
    {
        [Required(ErrorMessage = "Slider Image is required")]
        public IFormFile SliderImage { get; set; } = null!;
        [Required(ErrorMessage = "Title is required")]
        [StringLength(255, ErrorMessage = "Title must be less than 255 characters")]
        [RegularExpression(@"^[a-zA-Z0-9_\-\.]+$", ErrorMessage = "Title can only contain letters, numbers, underscores, hyphens, and periods")]
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ButtonUrl { get; set; } = string.Empty;
        public string ButtonText { get; set; } = string.Empty;
        public int Order { get; set; }
    }
}
