using Microsoft.EntityFrameworkCore;
using Pustok.Models;

namespace Pustok.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Image> Images => Set<Image>();
    public DbSet<BookTags> BookTags => Set<BookTags>();
    public DbSet<BookImage> BookImages => Set<BookImage>();
    public DbSet<Slider> Sliders => Set<Slider>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        SeedData.Configure(modelBuilder);
    }
}
