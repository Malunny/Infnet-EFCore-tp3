using Infnet_efcore_tp3.Models;
using Microsoft.EntityFrameworkCore;

namespace Infnet_efcore_tp3.Data;

public class CityBreaksContext : DbContext
{
    public DbSet<Country> Countries { get; set; }
    public DbSet<City> Cities { get; set; }
    
    public CityBreaksContext(DbContextOptions<CityBreaksContext> options) : base(options)
    {
        
    }
}