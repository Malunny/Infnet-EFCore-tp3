using Infnet_efcore_tp3.Models;
using Infnet_efcore_tp3.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Infnet_efcore_tp3.Pages;

public class FilterPropertiesModel(IPropertyService propertyService) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public decimal? MinPrice { get; set; }

    [BindProperty(SupportsGet = true)]
    public decimal? MaxPrice { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? CityName { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? PropertyName { get; set; }

    public IEnumerable<Property> Properties { get; set; } = [];

    public async Task OnGetAsync()
    {
        Properties = await propertyService.GetFilteredAsync(MinPrice, MaxPrice, CityName, PropertyName);
    }
    
    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        await propertyService.DeleteAsync(id);

        return Page();
    }
}