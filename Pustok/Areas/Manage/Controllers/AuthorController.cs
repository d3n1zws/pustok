using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pustok.Areas.Manage.Dtos.AuthorDto;
using Pustok.Data;
using Pustok.Models;

namespace Pustok.Areas.Manage.Controllers
{
    [Area("Manage")]
    [Authorize]
    public class AuthorController(ApplicationDbContext context) : Controller
    {
        public IActionResult Index()
        {
            var authors = context.Authors
                .Include(x => x.Books)
                .AsNoTracking()
                .ToList();

            return View(authors);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AuthorCreateDto authorDto)
        {
            if (!ModelState.IsValid)
                return View(authorDto);

            if (await context.Authors.AnyAsync(x => x.Name.ToLower() == authorDto.Name.ToLower()))
            {
                ModelState.AddModelError("Name", "This name already exists");
                return View(authorDto);
            }

            var author = new Author
            {
                Name = authorDto.Name
            };

            context.Authors.Add(author);
            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Detail(Guid id)
        {
            var author = await context.Authors
                .Include(x => x.Books)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (author is null)
                return NotFound();

            return View(author);
        }

        public async Task<IActionResult> Update(Guid id)
        {
            var author = await context.Authors.FindAsync(id);

            if (author is null)
                return NotFound();

            return View(new AuthorUpdateDto
            {
                Id = author.Id,
                Name = author.Name
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(AuthorUpdateDto authorDto)
        {
            if (!ModelState.IsValid)
                return View(authorDto);

            var author = await context.Authors.FindAsync(authorDto.Id);

            if (author is null)
                return NotFound();

            if (await context.Authors.AnyAsync(x => x.Id != authorDto.Id && x.Name.ToLower() == authorDto.Name.ToLower()))
            {
                ModelState.AddModelError("Name", "This name already exists");
                return View(authorDto);
            }

            author.Name = authorDto.Name;
            await context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(Guid id)
        {
            var author = await context.Authors
                .Include(x => x.Books)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (author is null)
                return NotFound();

            return View(author);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var author = await context.Authors
                .Include(x => x.Books)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (author is null)
                return NotFound();

            if (author.Books.Count > 0)
            {
                TempData["Error"] = "This author cannot be deleted because they have books.";
                return RedirectToAction(nameof(Index));
            }

            context.Authors.Remove(author);
            await context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
