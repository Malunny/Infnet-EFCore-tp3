using Infnet_efcore_tp3.Data;
using Infnet_efcore_tp3.Models;
using Infnet_efcore_tp3.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Infnet_efcore_tp3.Services;

public class PropertyService(CityBreaksContext context) : IPropertyService
{
    public async Task Create(Property property)
    {
        await context.Properties.AddAsync(property);
        await context.SaveChangesAsync();
    }

    public async Task<Property> GetById(int id)
    {
        return await context.Properties
            .FirstOrDefaultAsync(p => p.Id == id && p.DeletedAt != null);
    }
    
    public async Task<IEnumerable<Property>> GetFilteredAsync(
        decimal? minPrice, 
        decimal? maxPrice, 
        string? cityName, 
        string? propertyName)
    {
        IQueryable<Property> query = context.Properties
            .Include(p => p.City)
            .Where(p => p.DeletedAt == null);

        if (minPrice.HasValue)
        {
            query = query.Where(p => p.PricePerNight >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(p => p.PricePerNight <= maxPrice.Value);
        }

        if (!string.IsNullOrWhiteSpace(cityName))
        {
            query = query.Where(p => p.City.Name.Contains(cityName));
        }

        if (!string.IsNullOrWhiteSpace(propertyName))
        {
            query = query.Where(p => p.Name.Contains(propertyName));
        }

        return await query.ToListAsync();
    }
    
    public async Task DeleteAsync(int id)
    {
        var property = await context.Properties.FindAsync(id);
        
        if (property != null)
        {
            property.DeletedAt = DateTime.Now;
            await context.SaveChangesAsync(); 
        }
    }
}