using Infnet_efcore_tp3.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infnet_efcore_tp3.Data.Configurations;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.Property(p => p.Name)
            .HasColumnName("Name");

        builder.Property(p => p.Id)
            .HasColumnName("Id");

        builder.HasData(new City[]
        {
            new City
            {
                Id = 1,
                Name = "Rio de Janeiro",
                CountryId = 1
            },
            new City
            {
                Id = 2,
                Name = "Cabo Frio",
                CountryId = 1
            },
            new City
            {
                Id = 3,
                Name = "São Pedro da Aldeia",
                CountryId = 1
            }
        });
    }
}