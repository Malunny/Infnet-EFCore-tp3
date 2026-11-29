using Infnet_efcore_tp3.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infnet_efcore_tp3.Data.Configurations;

public class PropertyConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> builder)
    {
        builder.Property(p => p.Name)
            .HasColumnName("Name")
            .HasMaxLength(100);

        builder.Property(p => p.PricePerNight)
            .HasColumnName("PricePerNight");

        builder.Property(p => p.Id)
            .HasColumnName("Id");

        builder.HasData(new Property[]
        {
            new Property
            {
                Id = 1,
                CityId = 1,
                Name = "Populosa",
                PricePerNight = 200M
            }
        });
    }
}