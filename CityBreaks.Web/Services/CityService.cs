using Infnet_efcore_tp3.Data;
using Infnet_efcore_tp3.Models;
using Infnet_efcore_tp3.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Infnet_efcore_tp3.Services;

public class CityService(CityBreaksContext context) : ICityService
{
    public async Task<List<City>> GetAllAsync()
    {
        return await context.Cities
            .Include(c => c.Country)
            .Include(c => c.Properties)
            .ToListAsync();
    }

    public async Task<City> GetByNameAsync(string name)
    {
        return await context.Cities
            .Include(c => c.Country)
            .Include(c => c.Properties)
            .FirstAsync(c => EF.Functions.Collate(c.Name, "NOCASE") == name);
    }
}