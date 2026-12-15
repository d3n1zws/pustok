using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pustok.Models;

namespace Pustok.Configurations;

public class SliderConfiguration : IEntityTypeConfiguration<Slider>
{
    public void Configure(EntityTypeBuilder<Slider> builder)
    {
        builder.ToTable("Sliders");
        builder.HasKey(slider => slider.Id);

        builder.Property(slider => slider.SliderImage)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(slider => slider.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(slider => slider.Description)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(slider => slider.ButtonUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(slider => slider.ButtonText)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(slider => slider.Order)
            .IsRequired();
    }
}
