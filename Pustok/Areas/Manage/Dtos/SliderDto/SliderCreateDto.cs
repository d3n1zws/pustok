using System.ComponentModel.DataAnnotations;

namespace Pustok.Areas.Manage.Dtos.SliderDto
{
    public class SliderCreateDto
    {
        [Required(ErrorMessage = "Slider Image is required")]
        [StringLength(255, ErrorMessage = "Slider Image must be less than 255 characters")]
        [RegularExpression(@"^[a-zA-Z0-9_\-\.]+$", ErrorMessage = "Slider Image can only contain letters, numbers, underscores, hyphens, and periods")]
        [Required(ErrorMessage = "Title is required")]

        public string SliderImage { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ButtonUrl { get; set; } = string.Empty;
        public string ButtonText { get; set; } = string.Empty;
        public int Order { get; set; }
    }
}
