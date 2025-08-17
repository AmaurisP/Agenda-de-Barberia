using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using AgendaBarberia.Services;
using AgendaBarberia.Models;
using System.Globalization;

public class ReservarModel : PageModel
{
    private readonly DataStore _store;
    private readonly BookingService _booking;
    public ReservarModel(DataStore store, BookingService booking)
    {
        _store = store; _booking = booking;
    }

    [BindProperty]
    public ReserveInput Input { get; set; } = new();

    [BindProperty]
    public List<Guid> SelectedServices { get; set; } = new();

    public List<Service> Services { get; set; } = new();
    public List<SelectListItem> BarberOptions { get; set; } = new();
    public List<DateTime> Slots { get; set; } = new();

    public void OnGet()
    {
        LoadLists();
        if (Input.BarberId == Guid.Empty && BarberOptions.Any())
        {
            Input.BarberId = Guid.Parse(BarberOptions.First().Value!);
        }
        if (Input.Date == default) Input.Date = DateOnly.FromDateTime(DateTime.Today);
        Slots = _booking.GetSlots(Input.Date, Input.BarberId).ToList();
    }

    public IActionResult OnPost()
    {
        LoadLists();
        if (SelectedServices == null || !SelectedServices.Any())
        {
            ModelState.AddModelError(string.Empty, "Selecciona al menos un servicio.");
        }
        if (!ModelState.IsValid)
        {
            Slots = _booking.GetSlots(Input.Date, Input.BarberId).ToList();
            return Page();
        }

        var dt = DateTime.ParseExact($"{Input.Date:yyyy-MM-dd} {Input.Time}", "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        var ap = _booking.Book(Input.BarberId, Input.FullName, Input.Phone, Input.Email, dt, SelectedServices);

        return RedirectToPage("Confirmacion", new { id = ap.Id });
    }

    private void LoadLists()
    {
        Services = _store.Services.Where(s => s.Active).ToList();
        BarberOptions = _store.Barbers.Where(b => b.Active)
            .Select(b => new SelectListItem { Text = b.Name, Value = b.Id.ToString() })
            .ToList();
        if (Input.Date == default) Input.Date = DateOnly.FromDateTime(DateTime.Today);
        if (Input.BarberId == Guid.Empty && BarberOptions.Any())
            Input.BarberId = Guid.Parse(BarberOptions.First().Value!);
        Slots = _booking.GetSlots(Input.Date, Input.BarberId).ToList();
    }

    public string FormatDOP(decimal amount) => string.Format(new CultureInfo("es-DO"), "{0:C}", amount);

    public class ReserveInput
    {
        public Guid BarberId { get; set; }
        public DateOnly Date { get; set; }
        public string Time { get; set; } = "09:00";
        public string FullName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string? Email { get; set; }
    }
}
