using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pustok.Models;

namespace Pustok.Configurations;

public class BookImageConfiguration : IEntityTypeConfiguration<BookImage>
{
    public void Configure(EntityTypeBuilder<BookImage> builder)
    {
        builder.ToTable("BookImages");

        builder.HasKey(bookImage => bookImage.Id);

        builder.HasIndex(bookImage => new { bookImage.BookId, bookImage.ImageId })
            .IsUnique();

        builder.HasOne(bookImage => bookImage.Book)
            .WithMany(book => book.BookImages)
            .HasForeignKey(bookImage => bookImage.BookId)
            .HasConstraintName("FK_BookImages_Books_BookId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(bookImage => bookImage.Image)
            .WithMany(image => image.BookImages)
            .HasForeignKey(bookImage => bookImage.ImageId)
            .HasConstraintName("FK_BookImages_Images_ImageId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
