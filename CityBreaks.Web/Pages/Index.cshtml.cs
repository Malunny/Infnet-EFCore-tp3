using Infnet_efcore_tp3.Models;
using Infnet_efcore_tp3.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class IndexModel(ICityService cityService, IPropertyService propertyService) : PageModel
{
    public IEnumerable<City> Cities { get; set; } = [];

    public async Task OnGetAsync()
    {
        Cities = await cityService.GetAllAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        await propertyService.DeleteAsync(id);
        return RedirectToPage();
    }
}