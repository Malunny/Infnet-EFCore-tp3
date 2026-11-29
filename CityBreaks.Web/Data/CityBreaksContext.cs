using Infnet_efcore_tp3.Data.Configurations;
using Infnet_efcore_tp3.Models;
using Microsoft.EntityFrameworkCore;

namespace Infnet_efcore_tp3.Data;

public class CityBreaksContext : DbContext
{
    public DbSet<Country> Countries { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<Property> Properties { get; set; }
    
    public CityBreaksContext(DbContextOptions<CityBreaksContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfiguration(new CityConfiguration());
        builder.ApplyConfiguration(new PropertyConfiguration());
        builder.ApplyConfiguration(new CountryConfiguration());
    }
}