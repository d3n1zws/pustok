using System.ComponentModel.DataAnnotations;

namespace Pustok.ViewModels
{
    public class UserLoginVm
    {        
        [Required]
        [StringLength(maximumLength: 50)]
        public string UserNameOrEmail { get; set; } = null!;
        [Required]
        [StringLength(maximumLength: 100)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;
        [Display(Name = "Remember Me")]
        [Required]
        public bool RememberMe { get; set; }
    }
}
