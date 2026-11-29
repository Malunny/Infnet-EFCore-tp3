using Infnet_efcore_tp3.Models;

namespace Infnet_efcore_tp3.Services.Contracts;

public interface IPropertyService
{
    Task Create(Property property);
    Task<Property> GetById(int id);
    Task DeleteAsync(int id);

    Task<IEnumerable<Property>> GetFilteredAsync(decimal? minPrice, decimal? maxPrice, string? cityName, string? propertyName);
}