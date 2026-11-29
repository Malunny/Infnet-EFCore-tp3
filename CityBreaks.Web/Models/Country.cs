namespace Infnet_efcore_tp3.Models;

public class Country
{
    public int Id { get; set; }
    public string CountryCode { get; set; }
    public string CountryName { get; set; }
    public List<City> Cities { get; set; }
}