using Infnet_efcore_tp3.Models;
using Infnet_efcore_tp3.Services;
using Infnet_efcore_tp3.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Infnet_efcore_tp3.Pages;

public class IndexModel(ICityService cityService) : PageModel
{
    public List<City> Cities { get; set; }
    public async Task OnGetAsync()
    {
        Cities = await cityService.GetAllAsync();
    }
}