using System.ComponentModel.DataAnnotations;

namespace Pustok.ViewModels
{
    public class UserRegisterVm
    {
        [Required]
        [StringLength(minimumLength : 5maximumLength:30)]
        public string FullName { get; set; } = null!;
        [Required]
        [StringLength(maximumLength:50)]
        public string Email { get; set; } = null!;
        [Required]
        [StringLength(MinimumLength  6)]
        public string Password { get; set; } = null!;
        [Required]
        public string RepeatPassword { get; set; } = null!;
        [Required] 
        public string UserName { get; set; } = null!;
    }
}
