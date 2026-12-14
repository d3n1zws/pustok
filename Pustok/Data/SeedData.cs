using Microsoft.EntityFrameworkCore;
using Pustok.Models;

namespace Pustok.Data;

public static class SeedData
{
    private static readonly Guid Author1 = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid Author2 = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid Author3 = Guid.Parse("33333333-3333-3333-3333-333333333333");
    private static readonly Guid Author4 = Guid.Parse("44444444-4444-4444-4444-444444444444");
    private static readonly Guid Author5 = Guid.Parse("55555555-5555-5555-5555-555555555555");

    private static readonly Guid Tag1 = Guid.Parse("11111111-aaaa-aaaa-aaaa-111111111111");
    private static readonly Guid Tag2 = Guid.Parse("22222222-aaaa-aaaa-aaaa-222222222222");
    private static readonly Guid Tag3 = Guid.Parse("33333333-aaaa-aaaa-aaaa-333333333333");
    private static readonly Guid Tag4 = Guid.Parse("44444444-aaaa-aaaa-aaaa-444444444444");
    private static readonly Guid Tag5 = Guid.Parse("55555555-aaaa-aaaa-aaaa-555555555555");
    private static readonly Guid Tag6 = Guid.Parse("66666666-aaaa-aaaa-aaaa-666666666666");
    private static readonly Guid Tag7 = Guid.Parse("77777777-aaaa-aaaa-aaaa-777777777777");

    private static readonly Guid Book1 = Guid.Parse("11111111-bbbb-bbbb-bbbb-111111111111");
    private static readonly Guid Book2 = Guid.Parse("22222222-bbbb-bbbb-bbbb-222222222222");
    private static readonly Guid Book3 = Guid.Parse("33333333-bbbb-bbbb-bbbb-333333333333");
    private static readonly Guid Book4 = Guid.Parse("44444444-bbbb-bbbb-bbbb-444444444444");
    private static readonly Guid Book5 = Guid.Parse("55555555-bbbb-bbbb-bbbb-555555555555");
    private static readonly Guid Book6 = Guid.Parse("66666666-bbbb-bbbb-bbbb-666666666666");
    private static readonly Guid Book7 = Guid.Parse("77777777-bbbb-bbbb-bbbb-777777777777");
    private static readonly Guid Book8 = Guid.Parse("88888888-bbbb-bbbb-bbbb-888888888888");
    private static readonly Guid Book9 = Guid.Parse("99999999-bbbb-bbbb-bbbb-999999999999");
    private static readonly Guid Book10 = Guid.Parse("aaaaaaaa-bbbb-bbbb-bbbb-aaaaaaaaaaaa");

    private static readonly Guid Image1 = Guid.Parse("11111111-cccc-cccc-cccc-111111111111");
    private static readonly Guid Image2 = Guid.Parse("22222222-cccc-cccc-cccc-222222222222");
    private static readonly Guid Image3 = Guid.Parse("33333333-cccc-cccc-cccc-333333333333");
    private static readonly Guid Image4 = Guid.Parse("44444444-cccc-cccc-cccc-444444444444");
    private static readonly Guid Image5 = Guid.Parse("55555555-cccc-cccc-cccc-555555555555");
    private static readonly Guid Image6 = Guid.Parse("66666666-cccc-cccc-cccc-666666666666");
    private static readonly Guid Image7 = Guid.Parse("77777777-cccc-cccc-cccc-777777777777");
    private static readonly Guid Image8 = Guid.Parse("88888888-cccc-cccc-cccc-888888888888");
    private static readonly Guid Image9 = Guid.Parse("99999999-cccc-cccc-cccc-999999999999");
    private static readonly Guid Image10 = Guid.Parse("aaaaaaaa-cccc-cccc-cccc-aaaaaaaaaaaa");
    private static readonly Guid Image11 = Guid.Parse("bbbbbbbb-cccc-cccc-cccc-bbbbbbbbbbbb");
    private static readonly Guid Image12 = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
    private static readonly Guid Image13 = Guid.Parse("dddddddd-cccc-cccc-cccc-dddddddddddd");
    private static readonly Guid Image14 = Guid.Parse("eeeeeeee-cccc-cccc-cccc-eeeeeeeeeeee");
    private static readonly Guid Image15 = Guid.Parse("ffffffff-cccc-cccc-cccc-ffffffffffff");
    private static readonly Guid Image16 = Guid.Parse("11111111-dddd-dddd-dddd-111111111111");
    private static readonly Guid Image17 = Guid.Parse("22222222-dddd-dddd-dddd-222222222222");
    private static readonly Guid Image18 = Guid.Parse("33333333-dddd-dddd-dddd-333333333333");
    private static readonly Guid Image19 = Guid.Parse("44444444-dddd-dddd-dddd-444444444444");
    private static readonly Guid Image20 = Guid.Parse("55555555-dddd-dddd-dddd-555555555555");
    private static readonly Guid Image21 = Guid.Parse("66666666-dddd-dddd-dddd-666666666666");
    private static readonly Guid Image22 = Guid.Parse("77777777-dddd-dddd-dddd-777777777777");
    private static readonly Guid Image23 = Guid.Parse("88888888-dddd-dddd-dddd-888888888888");
    private static readonly Guid Image24 = Guid.Parse("99999999-dddd-dddd-dddd-999999999999");
    private static readonly Guid Image25 = Guid.Parse("aaaaaaaa-dddd-dddd-dddd-aaaaaaaaaaaa");

    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>().HasData(
            new Author { Id = Author1, Name = "Jorge Luis Borges" },
            new Author { Id = Author2, Name = "Robert A. Heinlein" },
            new Author { Id = Author3, Name = "Robert Silverberg" },
            new Author { Id = Author4, Name = "Neal Stephenson" },
            new Author { Id = Author5, Name = "Neil Gaiman" });

        modelBuilder.Entity<Tag>().HasData(
            new Tag { Id = Tag1, Name = "Fiction" },
            new Tag { Id = Tag2, Name = "Science Fiction" },
            new Tag { Id = Tag3, Name = "Fantasy" },
            new Tag { Id = Tag4, Name = "Classic" },
            new Tag { Id = Tag5, Name = "Short Stories" },
            new Tag { Id = Tag6, Name = "Horror" },
            new Tag { Id = Tag7, Name = "Writing" });

        modelBuilder.Entity<Book>().HasData(
            Book(Book1, "Ficciones", Author1, 18.99m, "product-1.jpg", "product-details-1.jpg"),
            Book(Book2, "Great Sf Heinlein Bxs", Author2, 22.50m, "product-2.jpg", "product-details-2.jpg"),
            Book(Book3, "The Science Fiction Hall of Fame - Volume One", Author3, 24.99m, "product-3.jpg", "product-details-3.jpg"),
            Book(Book4, "Cryptonomicon", Author4, 29.99m, "product-4.jpg", "product-details-4.jpg"),
            Book(Book5, "Smoke and Mirrors", Author5, 16.99m, "product-5.jpg", "product-details-5.jpg"),
            Book(Book6, "Wild Seed", Author5, 19.99m, "product-6.jpg", "product-details-1.jpg"),
            Book(Book7, "Trigger Warning", Author5, 17.50m, "product-7.jpg", "product-details-2.jpg"),
            Book(Book8, "An Introduction to Fiction", Author3, 21.99m, "product-8.jpg", "product-details-3.jpg"),
            Book(Book9, "Hothouse", Author3, 15.99m, "product-9.jpg", "product-details-4.jpg"),
            Book(Book10, "Writing Fiction", Author3, 27.99m, "product-10.jpg", "product-details-5.jpg"));

        var imageFiles = new[]
        {
            "product-1.jpg", "product-2.jpg", "product-3.jpg", "product-4.jpg", "product-5.jpg",
            "product-6.jpg", "product-7.jpg", "product-8.jpg", "product-9.jpg", "product-10.jpg",
            "product-11.jpg", "product-12.jpg", "product-13.jpg", "product-details-1.jpg", "product-details-2.jpg",
            "product-details-3.jpg", "product-details-4.jpg", "product-details-5.jpg", "cart-product-1.jpg",
            "product-1.jpg", "product-2.jpg", "product-3.jpg", "product-4.jpg", "product-5.jpg", "product-6.jpg"
        };
        var imageIds = new[]
        {
            Image1, Image2, Image3, Image4, Image5, Image6, Image7, Image8, Image9, Image10,
            Image11, Image12, Image13, Image14, Image15, Image16, Image17, Image18, Image19, Image20,
            Image21, Image22, Image23, Image24, Image25
        };
        modelBuilder.Entity<Image>().HasData(
            imageIds.Select((id, index) => new Image { Id = id, ImageUrl = $"/image/products/{imageFiles[index]}" }));

        var bookIds = new[] { Book1, Book2, Book3, Book4, Book5, Book6, Book7, Book8, Book9, Book10 };
        modelBuilder.Entity<BookTags>().HasData(
            new BookTags { Id = Guid.Parse("10000000-eeee-eeee-eeee-000000000001"), BookId = Book1, TagId = Tag1 },
            new BookTags { Id = Guid.Parse("10000000-eeee-eeee-eeee-000000000002"), BookId = Book1, TagId = Tag4 },
            new BookTags { Id = Guid.Parse("10000000-eeee-eeee-eeee-000000000003"), BookId = Book2, TagId = Tag2 },
            new BookTags { Id = Guid.Parse("10000000-eeee-eeee-eeee-000000000004"), BookId = Book3, TagId = Tag2 },
            new BookTags { Id = Guid.Parse("10000000-eeee-eeee-eeee-000000000005"), BookId = Book3, TagId = Tag4 },
            new BookTags { Id = Guid.Parse("10000000-eeee-eeee-eeee-000000000006"), BookId = Book4, TagId = Tag2 },
            new BookTags { Id = Guid.Parse("10000000-eeee-eeee-eeee-000000000007"), BookId = Book5, TagId = Tag3 },
            new BookTags { Id = Guid.Parse("10000000-eeee-eeee-eeee-000000000008"), BookId = Book5, TagId = Tag6 },
            new BookTags { Id = Guid.Parse("10000000-eeee-eeee-eeee-000000000009"), BookId = Book6, TagId = Tag3 },
            new BookTags { Id = Guid.Parse("10000000-eeee-eeee-eeee-000000000010"), BookId = Book7, TagId = Tag5 },
            new BookTags { Id = Guid.Parse("10000000-eeee-eeee-eeee-000000000011"), BookId = Book8, TagId = Tag7 },
            new BookTags { Id = Guid.Parse("10000000-eeee-eeee-eeee-000000000012"), BookId = Book9, TagId = Tag2 },
            new BookTags { Id = Guid.Parse("10000000-eeee-eeee-eeee-000000000013"), BookId = Book10, TagId = Tag7 });

        modelBuilder.Entity<BookImage>().HasData(
            imageIds.Select((imageId, index) => new BookImage
            {
                Id = Guid.Parse($"20000000-eeee-eeee-eeee-{index + 1:000000000000}"),
                BookId = bookIds[index % bookIds.Length],
                ImageId = imageId
            }));
    }

    private static Book Book(Guid id, string name, Guid authorId, decimal price, string mainImageFile, string hoverImageFile)
    {
        return new Book
        {
            Id = id,
            Name = name,
            Description = $"A fiction book from Open Library: {name}.",
            DiscountPercent = 10,
            Price = price,
            Code = $"FICTION-{Path.GetFileNameWithoutExtension(mainImageFile)}",
            InStock = true,
            InFeatured = id == Book1 || id == Book3 || id == Book5,
            IsNew = id == Book7 || id == Book10,
            MainImageUrl = $"/image/products/{mainImageFile}",
            HoverImageUrl = $"/image/products/{hoverImageFile}",
            AuthorId = authorId
        };
    }
}
