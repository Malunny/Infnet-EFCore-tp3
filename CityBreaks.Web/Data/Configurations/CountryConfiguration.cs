using Infnet_efcore_tp3.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infnet_efcore_tp3.Data.Configurations;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.Property(p => p.CountryName)
            .HasColumnName("CountryName")
            .HasMaxLength(100);

        builder.Property(p => p.CountryCode)
            .HasColumnName("CountryCode");
        
        builder.Property(p => p.Id)
            .HasColumnName("Id");

        builder.HasData(new Country
        {
            Id = 1,
            CountryName = "Brasil",
            CountryCode = "BRA",
        });
    }
}