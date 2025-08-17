using Microsoft.AspNetCore.Mvc.RazorPages;
using AgendaBarberia.Services;
using AgendaBarberia.Models;
using System.Globalization;

public class ServiciosModel : PageModel
{
    private readonly DataStore _store;
    public List<Service> Services { get; set; } = new();
    public ServiciosModel(DataStore store){ _store = store; }

    public string FormatDOP(decimal amount) => string.Format(new CultureInfo("es-DO"), "{0:C}", amount);

    public void OnGet()
    {
        Services = _store.Services.Where(s => s.Active).OrderBy(s => s.Price).ToList();
    }
}
