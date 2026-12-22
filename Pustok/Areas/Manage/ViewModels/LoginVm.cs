using Pustok.Areas.Manage.Dtos.AdminDtos;

namespace Pustok.Areas.Manage.ViewModels;

public class LoginVm
{
    public AdminLoginDto LoginDto { get; set; } = new();
    public string? ErrorMessage { get; set; }
}
