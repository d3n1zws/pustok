using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pustok.Data;
using Pustok.ViewModels;

namespace Pustok.Controllers
{
    public class BookController(ApplicationDbContext context) : Controller
    {
        public IActionResult BookModal(Guid Id)
        {
            var book = context.Books
            .AsNoTracking()
            .Include(b => b.Author)
            .Include(b => b.BookImages)
            .ThenInclude(bi => bi.Image)
            .Include(b => b.BookTags)
            .ThenInclude(bt => bt.Tag)
            .FirstOrDefault(b => b.Id == Id);
            if (book == null)
                return NotFound();
            return PartialView("_BookModalPartial", book);
        }
        public IActionResult Details(Guid Id)
        {
            var book = context.Books
            .AsNoTracking()
            .Include(b => b.Author)
            .Include(b => b.BookImages)
            .ThenInclude(bi => bi.Image)
            .Include(b => b.BookTags)
            .ThenInclude(bt => bt.Tag)
            .FirstOrDefault(b => b.Id == Id);

            if (book == null)
                return NotFound();
            DetailVm detailVm = new()
            {
                Book = book,
                RelatedBooks = context.Books
                .AsNoTracking()
                .Include(b => b.Author)
                .Include(b => b.BookImages)
                .Where(b => b.Id != Id && b.AuthorId == book.AuthorId)
                .ToList()
            };
            return View(detailVm);
        }
    }
}
