using Infnet_efcore_tp3.Data;
using Infnet_efcore_tp3.Models;
using Infnet_efcore_tp3.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Infnet_efcore_tp3.Pages;

public class EditProperty(ICityService cityService, IPropertyService propertyService, CityBreaksContext context) : PageModel
{
    [BindProperty] public Property EdittedProperty { get; set; }
    public Dictionary<int, string> CityIds { get; set; }
    
    public async Task OnGetAsync(int id)
    {
        EdittedProperty = await propertyService.GetById(id);
        CityIds = (await cityService.GetAllAsync()).ToDictionary(k => k.Id, v => v.Name);
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var property = await context.Properties.FindAsync(id);
        CityIds = (await cityService.GetAllAsync()).ToDictionary(k => k.Id, v => v.Name);
        
        var modelUpdated = await TryUpdateModelAsync(
            property, 
            nameof(Property),
            p => p.Name,
            p => p.PricePerNight,
            p => p.CityId);

        if (modelUpdated)
        {
            await context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }

        return Page();
    }
}