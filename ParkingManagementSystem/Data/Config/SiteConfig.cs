using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingManagementSystem.Models;

namespace ParkingManagementSystem.Data.Config
{
    internal class SiteConfig : IEntityTypeConfiguration<Site>
    {
        public void Configure(EntityTypeBuilder<Site> builder)
        {
            builder
                .ToTable("sites")
                .HasKey(s => s.Id);

            builder.Property(s => s.Name).IsRequired().HasMaxLength(100);
            builder.Property(s => s.Lat).IsRequired().HasMaxLength(25);
            builder.Property(s => s.Long).IsRequired().HasMaxLength(25);

            builder.HasData(
                new Site(Guid.Parse("7c8d24cf-0f3c-4d3f-8014-0b44b0cbbc43"), "Site A", "40.7128 N", "74.0060 W"),
                new Site(Guid.Parse("4f0c3b03-2b0b-4a13-b4f2-3aa5e66d0c42"), "Site B", "51.5074 N", "0.1278 W"),
                new Site(Guid.Parse("d4abe2d6-6f94-404d-9903-9da47adf7b35"), "Site C", "51.5074 N", "0.1278 W")
                );
        }
    }
}
