using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pustok.Data;

namespace Pustok.Controllers;

public class AuthorController(ApplicationDbContext context) : Controller
{
    public IActionResult Index()
    {
        var authors = context.Authors
            .AsNoTracking()
            .Select(author => new AuthorIndexItemVm
            {
                Id = author.Id,
                Name = author.Name,
                BookCount = author.Books.Count
            })
            .OrderBy(author => author.Name)
            .ToList();

        return View(authors);
    }
}

public class AuthorIndexItemVm
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int BookCount { get; set; }
}
