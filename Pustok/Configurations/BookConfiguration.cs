using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pustok.Models;

namespace Pustok.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("Books");

        builder.HasKey(book => book.Id);

        builder.Property(book => book.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(book => book.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(book => book.DiscountPercent)
            .HasPrecision(5, 2);

        builder.Property(book => book.Price)
            .HasPrecision(18, 2);

        builder.Property(book => book.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(book => book.Code)
            .IsUnique();

        builder.Property(book => book.MainImageUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(book => book.HoverImageUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasOne(book => book.Author)
            .WithMany(author => author.Books)
            .HasForeignKey(book => book.AuthorId)
            .HasConstraintName("FK_Books_Authors_AuthorId")
            .OnDelete(DeleteBehavior.Restrict);
    }
}



