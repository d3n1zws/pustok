using System.ComponentModel.DataAnnotations;

namespace Pustok.ViewModels
{
    public class UserRegisterVm
    {
        [Required]
        [StringLength(maximumLength:30)]
        [MinLength(6)]
        public string FullName { get; set; } = null!;
        [Required]
        [StringLength(maximumLength:50)]
        public string Email { get; set; } = null!;
        [Required]
        [StringLength(maximumLength: 100)]
        public string Password { get; set; } = null!;
        [Required]
        [Compare("Password")]
        [MinLength(6)]
        public string RepeatPassword { get; set; } = null!;
        [Required]
        [StringLength(maximumLength: 100)]
        [MinLength(6)]
        public string UserName { get; set; } = null!;
    }
}
