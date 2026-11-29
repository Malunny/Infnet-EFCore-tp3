using Infnet_efcore_tp3.Models;
using Infnet_efcore_tp3.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Infnet_efcore_tp3.Pages;

public class CreateProperty(ICityService cityService, IPropertyService propertyService) : PageModel
{
    [BindProperty] public Property Property { get; set; }
    public Dictionary<int, string> CityIds { get; set; }
    public async Task OnGet()
    {
        CityIds = (await cityService.GetAllAsync()).ToDictionary(k => k.Id, v => v.Name);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await propertyService.Create(Property);
        return RedirectToPage("./Index");
    }
}