using Infnet_efcore_tp3.Models;
using Infnet_efcore_tp3.Services;
using Infnet_efcore_tp3.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Infnet_efcore_tp3.Pages;

public class CityDetails(ICityService cityService) : PageModel
{
    public City City { get; set; }
    public async Task OnGetAsync([FromRoute] string name)
    {
        City = await cityService.GetByNameAsync(name);
    }
}