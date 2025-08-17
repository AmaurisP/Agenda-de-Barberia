using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using AgendaBarberia.Services;
using AgendaBarberia.Models;
using System.Globalization;

public class BarberoIndexModel : PageModel
{
    private readonly DataStore _store;
    private readonly BookingService _booking;
    private readonly IConfiguration _config;

    public BarberoIndexModel(DataStore store, BookingService booking, IConfiguration config)
    {
        _store = store; _booking = booking; _config = config;
    }

    [BindProperty(SupportsGet = true)] public string? pass { get; set; }
    [BindProperty(SupportsGet = true)] public DateOnly date { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public bool Authorized => pass == _config.GetValue<string>("BarberoPassword");
    public string Pass => pass ?? "";
    public DateOnly Date => date;

    public List<Appointment> Appointments { get; set; } = new();

    public IActionResult OnGet()
    {
        if (!Authorized) return Page();
        Load();
        return Page();
    }

    public IActionResult OnPost(Guid id, string action, string pass)
    {
        this.pass = pass;
        if (!Authorized) return RedirectToPage();
        var ap = _store.Appointments.FirstOrDefault(a => a.Id == id);
        if (ap is not null)
        {
            if (action == "complete") ap.Status = "Completada";
            if (action == "cancel") ap.Status = "Cancelada";
        }
        _store.SaveAsync().GetAwaiter().GetResult();
        return RedirectToPage(new { pass = this.pass, date = this.date.ToString("yyyy-MM-dd") });
    }

    void Load()
    {
        Appointments = _store.Appointments
            .Where(a => DateOnly.FromDateTime(a.Start) == date)
            .OrderBy(a => a.Start)
            .ToList();
    }

    public string ClientName(Guid id) => _store.Clients.FirstOrDefault(c => c.Id == id)?.FullName ?? "N/D";
    public IEnumerable<Service> ServicesFor(Appointment a) => _store.Services.Where(s => a.ServiceIds.Contains(s.Id));
    public decimal TotalFor(Appointment a) => _booking.CalculateTotal(a.ServiceIds);
    public string FormatDOP(decimal amount) => string.Format(new CultureInfo("es-DO"), "{0:C}", amount);
}
