using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using AgendaBarberia.Services;
using AgendaBarberia.Models;
using System.Globalization;

public class ConfirmacionModel : PageModel
{
    private readonly DataStore _store;
    private readonly BookingService _booking;
    public ConfirmacionModel(DataStore store, BookingService booking){ _store = store; _booking = booking; }

    public Appointment? Appointment { get; set; }
    public Client? Client { get; set; }
    public Barber? Barber { get; set; }
    public List<Service> Services { get; set; } = new();
    public decimal Total { get; set; }

    public IActionResult OnGet(Guid id)
    {
        Appointment = _store.Appointments.FirstOrDefault(a => a.Id == id);
        if (Appointment is null) return RedirectToPage("Index");
        Client = _store.Clients.First(c => c.Id == Appointment.ClientId);
        Barber = _store.Barbers.First(b => b.Id == Appointment.BarberId);
        Services = _store.Services.Where(s => Appointment.ServiceIds.Contains(s.Id)).ToList();
        Total = _booking.CalculateTotal(Appointment.ServiceIds);
        return Page();
    }

    public string FormatDOP(decimal amount) => string.Format(new CultureInfo("es-DO"), "{0:C}", amount);
}
