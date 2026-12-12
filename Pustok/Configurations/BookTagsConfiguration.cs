using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pustok.Models;

namespace Pustok.Configurations;

public class BookTagsConfiguration : IEntityTypeConfiguration<BookTags>
{
    public void Configure(EntityTypeBuilder<BookTags> builder)
    {
        builder.ToTable("BookTags");

        builder.HasKey(bookTag => bookTag.Id);

        builder.HasIndex(bookTag => new { bookTag.BookId, bookTag.TagId })
            .IsUnique();

        builder.HasOne(bookTag => bookTag.Book)
            .WithMany(book => book.BookTags)
            .HasForeignKey(bookTag => bookTag.BookId)
            .HasConstraintName("FK_BookTags_Books_BookId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(bookTag => bookTag.Tag)
            .WithMany(tag => tag.BookTags)
            .HasForeignKey(bookTag => bookTag.TagId)
            .HasConstraintName("FK_BookTags_Tags_TagId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
