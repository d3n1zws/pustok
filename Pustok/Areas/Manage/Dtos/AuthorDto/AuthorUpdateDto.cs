using System.ComponentModel.DataAnnotations;

namespace Pustok.Areas.Manage.Dtos.AuthorDto;

public class AuthorUpdateDto
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Full Name is required")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Full Name must be between 3 and 50 characters")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Full Name can only contain letters and spaces")]
    public string Name { get; set; } = string.Empty;
}
