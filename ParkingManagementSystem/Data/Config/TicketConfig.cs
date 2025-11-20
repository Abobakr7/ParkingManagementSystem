using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingManagementSystem.Models;

namespace ParkingManagementSystem.Data.Config
{
    internal class TicketConfig : IEntityTypeConfiguration<Ticket>
    {
        public void Configure(EntityTypeBuilder<Ticket> builder)
        {
            builder
                .ToTable("tickets")
                .HasKey(t =>  t.Id);

            builder.Property(t => t.PlateNumber).IsRequired().HasMaxLength(50);
            builder.Property(t => t.Price).HasPrecision(5, 2).IsRequired();
            builder.Property(t => t.IsExtend).IsRequired();

            builder.Property(t => t.From).IsRequired().HasColumnType("timestamp with time zone");
            builder.Property(t => t.To).IsRequired().HasColumnType("timestamp with time zone");

            builder
                .HasOne(t => t.Site)
                .WithMany()
                .HasForeignKey(t => t.SiteId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(t => t.Tariff)
                .WithMany()
                .HasForeignKey(t => t.TariffId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
