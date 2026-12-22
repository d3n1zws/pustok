using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pustok.Areas.Manage.Dtos.BookDto;
using Pustok.Data;
using Pustok.Models;

namespace Pustok.Areas.Manage.Controllers;

[Area("Manage")]
[Authorize]
public class BookController(ApplicationDbContext context, IWebHostEnvironment environment) : Controller
{
    private const long MaxImageSize = 2 * 1024 * 1024;
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".gif", ".webp"];
    private static readonly string[] AllowedContentTypes = ["image/jpeg", "image/png", "image/gif", "image/webp"];

    public async Task<IActionResult> Index()
    {
        var books = await GetBooksQuery().OrderBy(book => book.Name).ToListAsync();
        return View(books);
    }

    public async Task<IActionResult> Create()
    {
        await LoadFormOptionsAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookCreateDto bookDto)
    {
        if (await context.Books.AnyAsync(book => book.Code == bookDto.Code))
            ModelState.AddModelError(nameof(bookDto.Code), "This code already exists.");

        if (!await context.Authors.AnyAsync(author => author.Id == bookDto.AuthorId))
            ModelState.AddModelError(nameof(bookDto.AuthorId), "Selected author does not exist.");

        var validTagIds = await GetValidTagIdsAsync(bookDto.TagIds);
        if (validTagIds.Count != bookDto.TagIds.Distinct().Count())
            ModelState.AddModelError(nameof(bookDto.TagIds), "One or more selected tags do not exist.");

        var uploadFiles = new[] { bookDto.MainImage, bookDto.HoverImage }
            .Concat(bookDto.AdditionalImages)
            .Where(file => file is not null)
            .Cast<IFormFile>()
            .ToList();
        ValidateImages(uploadFiles);

        if (!ModelState.IsValid)
        {
            await LoadFormOptionsAsync();
            return View(bookDto);
        }

        var savedFiles = new List<string>();
        try
        {
            var mainImageUrl = await SaveImageAsync(bookDto.MainImage!, savedFiles);
            var hoverImageUrl = await SaveImageAsync(bookDto.HoverImage!, savedFiles);
            var additionalImageUrls = new List<string>();
            foreach (var image in bookDto.AdditionalImages)
                additionalImageUrls.Add(await SaveImageAsync(image, savedFiles));

            var book = new Book
            {
                Name = bookDto.Name,
                Description = bookDto.Description,
                DiscountPercent = bookDto.DiscountPercent,
                Price = bookDto.Price,
                Code = bookDto.Code,
                InStock = bookDto.InStock,
                InFeatured = bookDto.InFeatured,
                IsNew = bookDto.IsNew,
                MainImageUrl = mainImageUrl,
                HoverImageUrl = hoverImageUrl,
                AuthorId = bookDto.AuthorId,
                BookTags = validTagIds.Select(tagId => new BookTags { TagId = tagId }).ToList(),
                BookImages = additionalImageUrls
                    .Select(imageUrl => new BookImage { Image = new Image { ImageUrl = imageUrl } })
                    .ToList()
            };

            context.Books.Add(book);
            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            DeleteFiles(savedFiles);
            throw;
        }
    }

    public async Task<IActionResult> Detail(Guid id)
    {
        var book = await GetBooksQuery().FirstOrDefaultAsync(book => book.Id == id);
        return book is null ? NotFound() : View(book);
    }

    public async Task<IActionResult> Update(Guid id)
    {
        var book = await GetBooksQuery().FirstOrDefaultAsync(book => book.Id == id);
        if (book is null)
            return NotFound();

        await LoadFormOptionsAsync();
        return View(ToUpdateDto(book));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(BookUpdateDto bookDto)
    {
        var book = await context.Books
            .Include(currentBook => currentBook.BookTags)
            .Include(currentBook => currentBook.BookImages)
            .ThenInclude(bookImage => bookImage.Image)
            .FirstOrDefaultAsync(currentBook => currentBook.Id == bookDto.Id);

        if (book is null)
            return NotFound();

        if (await context.Books.AnyAsync(currentBook => currentBook.Id != bookDto.Id && currentBook.Code == bookDto.Code))
            ModelState.AddModelError(nameof(bookDto.Code), "This code already exists.");

        if (!await context.Authors.AnyAsync(author => author.Id == bookDto.AuthorId))
            ModelState.AddModelError(nameof(bookDto.AuthorId), "Selected author does not exist.");

        var validTagIds = await GetValidTagIdsAsync(bookDto.TagIds);
        if (validTagIds.Count != bookDto.TagIds.Distinct().Count())
            ModelState.AddModelError(nameof(bookDto.TagIds), "One or more selected tags do not exist.");

        var uploadFiles = new[] { bookDto.MainImage, bookDto.HoverImage }
            .Concat(bookDto.AdditionalImages)
            .Where(file => file is not null)
            .Cast<IFormFile>()
            .ToList();
        ValidateImages(uploadFiles);

        if (!ModelState.IsValid)
        {
            await LoadFormOptionsAsync();
            return View(bookDto);
        }

        var savedFiles = new List<string>();
        var oldImageUrls = new List<string>();
        try
        {
            var mainImageUrl = bookDto.MainImage is null
                ? book.MainImageUrl
                : await SaveImageAsync(bookDto.MainImage, savedFiles);
            var hoverImageUrl = bookDto.HoverImage is null
                ? book.HoverImageUrl
                : await SaveImageAsync(bookDto.HoverImage, savedFiles);

            if (bookDto.MainImage is not null)
                oldImageUrls.Add(book.MainImageUrl);
            if (bookDto.HoverImage is not null)
                oldImageUrls.Add(book.HoverImageUrl);
            if (bookDto.AdditionalImages.Count > 0)
            {
                oldImageUrls.AddRange(book.BookImages.Select(bookImage => bookImage.Image.ImageUrl));
                context.BookImages.RemoveRange(book.BookImages);
                context.Images.RemoveRange(book.BookImages.Select(bookImage => bookImage.Image));
                var replacementImages = new List<BookImage>();
                foreach (var additionalImage in bookDto.AdditionalImages)
                {
                    var imageUrl = await SaveImageAsync(additionalImage, savedFiles);
                    replacementImages.Add(new BookImage
                    {
                        BookId = book.Id,
                        Image = new Image { ImageUrl = imageUrl }
                    });
                }
                book.BookImages = replacementImages;
                context.BookImages.AddRange(replacementImages);
            }

            book.Name = bookDto.Name;
            book.Description = bookDto.Description;
            book.DiscountPercent = bookDto.DiscountPercent;
            book.Price = bookDto.Price;
            book.Code = bookDto.Code;
            book.InStock = bookDto.InStock;
            book.InFeatured = bookDto.InFeatured;
            book.IsNew = bookDto.IsNew;
            book.MainImageUrl = mainImageUrl;
            book.HoverImageUrl = hoverImageUrl;
            book.AuthorId = bookDto.AuthorId;

            context.BookTags.RemoveRange(book.BookTags);
            book.BookTags = validTagIds.Select(tagId => new BookTags { BookId = book.Id, TagId = tagId }).ToList();
            context.BookTags.AddRange(book.BookTags);

            await context.SaveChangesAsync();
            DeleteFiles(oldImageUrls);
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            DeleteFiles(savedFiles);
            throw;
        }
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var book = await context.Books
            .Include(currentBook => currentBook.Author)
            .Include(currentBook => currentBook.BookImages)
            .ThenInclude(bookImage => bookImage.Image)
            .Include(currentBook => currentBook.BookTags)
            .ThenInclude(bookTag => bookTag.Tag)
            .AsNoTracking()
            .FirstOrDefaultAsync(currentBook => currentBook.Id == id);
        return book is null ? NotFound() : View(book);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var book = await context.Books
            .Include(currentBook => currentBook.BookImages)
            .ThenInclude(bookImage => bookImage.Image)
            .FirstOrDefaultAsync(currentBook => currentBook.Id == id);
        if (book is null)
            return NotFound();

        var imageUrls = new[] { book.MainImageUrl, book.HoverImageUrl }
            .Concat(book.BookImages.Select(bookImage => bookImage.Image.ImageUrl))
            .ToList();
        var additionalImages = book.BookImages.Select(bookImage => bookImage.Image).ToList();
        context.Images.RemoveRange(additionalImages);
        context.Books.Remove(book);
        await context.SaveChangesAsync();
        DeleteFiles(imageUrls);
        return RedirectToAction(nameof(Index));
    }

    private IQueryable<Book> GetBooksQuery() => context.Books
        .Include(book => book.Author)
        .Include(book => book.BookImages).ThenInclude(bookImage => bookImage.Image)
        .Include(book => book.BookTags).ThenInclude(bookTag => bookTag.Tag)
        .AsNoTracking();

    private async Task LoadFormOptionsAsync()
    {
        ViewBag.Authors = await context.Authors.AsNoTracking().OrderBy(author => author.Name).ToListAsync();
        ViewBag.Tags = await context.Tags.AsNoTracking().OrderBy(tag => tag.Name).ToListAsync();
    }

    private async Task<List<Guid>> GetValidTagIdsAsync(IEnumerable<Guid>? tagIds)
    {
        var requestedTagIds = (tagIds ?? []).Distinct().ToList();
        return await context.Tags.Where(tag => requestedTagIds.Contains(tag.Id)).Select(tag => tag.Id).ToListAsync();
    }

    private void ValidateImages(IEnumerable<IFormFile> files)
    {
        foreach (var file in files)
        {
            if (file.Length == 0 || file.Length > MaxImageSize)
            {
                ModelState.AddModelError(string.Empty, "Each image must be between 1 byte and 2 MB.");
                continue;
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension) || !AllowedContentTypes.Contains(file.ContentType.ToLowerInvariant()))
                ModelState.AddModelError(string.Empty, "Only JPG, JPEG, PNG, GIF, and WEBP images are allowed.");
        }
    }

    private async Task<string> SaveImageAsync(IFormFile file, ICollection<string> savedFiles)
    {
        var directory = Path.Combine(environment.WebRootPath, "image", "products");
        Directory.CreateDirectory(directory);
        var fileName = $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName).ToLowerInvariant()}";
        var physicalPath = Path.Combine(directory, fileName);
        await using var stream = new FileStream(physicalPath, FileMode.CreateNew);
        await file.CopyToAsync(stream);
        savedFiles.Add(physicalPath);
        return $"/image/products/{fileName}";
    }

    private void DeleteFiles(IEnumerable<string> pathsOrUrls)
    {
        var directory = Path.GetFullPath(Path.Combine(environment.WebRootPath, "image", "products")) + Path.DirectorySeparatorChar;
        foreach (var pathOrUrl in pathsOrUrls.Where(path => !string.IsNullOrWhiteSpace(path)))
        {
            var fileName = Path.GetFileName(pathOrUrl);
            var physicalPath = Path.Combine(directory, fileName);
            if (physicalPath.StartsWith(directory, StringComparison.OrdinalIgnoreCase) && System.IO.File.Exists(physicalPath))
                System.IO.File.Delete(physicalPath);
        }
    }

    private static BookUpdateDto ToUpdateDto(Book book) => new()
    {
        Id = book.Id,
        Name = book.Name,
        Description = book.Description,
        DiscountPercent = book.DiscountPercent,
        Price = book.Price,
        Code = book.Code,
        InStock = book.InStock,
        InFeatured = book.InFeatured,
        IsNew = book.IsNew,
        CurrentMainImageUrl = book.MainImageUrl,
        CurrentHoverImageUrl = book.HoverImageUrl,
        AuthorId = book.AuthorId,
        TagIds = book.BookTags.Select(bookTag => bookTag.TagId).ToList()
    };
}
