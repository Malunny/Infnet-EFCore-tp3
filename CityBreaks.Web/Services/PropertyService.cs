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