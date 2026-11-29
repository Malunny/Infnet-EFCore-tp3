using Infnet_efcore_tp3.Models;

namespace Infnet_efcore_tp3.Services.Contracts;

public interface ICityService
{
    Task<List<City>> GetAllAsync();
    Task<City> GetByNameAsync(string name);
}