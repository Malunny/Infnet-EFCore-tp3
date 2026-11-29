using Infnet_efcore_tp3.Models;

namespace Infnet_efcore_tp3.Services.Contracts;

public interface IPropertyService
{
    Task Create(Property property);
    Task<Property> GetById(int id);
    Task DeleteAsync(int id);
}