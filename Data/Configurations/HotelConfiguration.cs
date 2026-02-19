using HotelBookingApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBookingApp.Data.Configurations;

public class HotelConfiguration : IEntityTypeConfiguration<Hotel>
{
    public void Configure(EntityTypeBuilder<Hotel> builder)
    {
        builder.ToTable("Hotels");
        builder.HasKey(h => h.Id);
        builder.Property(h => h.Name).HasMaxLength(80).IsRequired();
        builder.Property(h => h.City).HasMaxLength(120).IsRequired();
        builder.Property(h => h.PricePerNight).HasPrecision(10, 2);
    }
}
