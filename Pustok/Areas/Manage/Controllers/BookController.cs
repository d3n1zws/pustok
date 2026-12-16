using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pustok.Data;

namespace Pustok.Areas.Manage.Controllers
{
    [Area("Manage")]
    public class BookController(ApplicationDbContext context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var books = await context.Books
                .Include(book => book.Author)
                .Include(book => book.BookImages)
                .ThenInclude(bookImage => bookImage.Image)
                .Include(book => book.BookTags)
                .ThenInclude(bookTag => bookTag.Tag)
                .AsNoTracking()
                .OrderBy(book => book.Name)
                .ToListAsync();

            return View(books);
        }
    }
}
