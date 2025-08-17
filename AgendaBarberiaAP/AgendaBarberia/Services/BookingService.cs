using AgendaBarberia.Models;
using System.Globalization;

namespace AgendaBarberia.Services;

public class BookingService
{
    private readonly DataStore _store;
    private readonly IConfiguration _config;
    private readonly TimeZoneInfo _tz;
    private readonly int _open;
    private readonly int _close;
    private readonly int _slotMinutes;
    private readonly int _daysAhead;

    public BookingService(DataStore store, IConfiguration config)
    {
        _store = store;
        _config = config;
        _open = _config.GetValue<int>("Booking:OpenHour", 9);
        _close = _config.GetValue<int>("Booking:CloseHour", 19);
        _slotMinutes = _config.GetValue<int>("Booking:SlotMinutes", 30);
        _daysAhead = _config.GetValue<int>("Booking:DaysAhead", 14);
        var tzid = _config.GetValue<string>("Booking:Timezone") ?? "America/Santo_Domingo";
        _tz = TimeZoneInfo.FindSystemTimeZoneById(tzid);
    }

    public IEnumerable<DateTime> GetSlots(DateOnly day, Guid barberId)
    {
        var startLocal = new DateTime(day.Year, day.Month, day.Day, _open, 0, 0, DateTimeKind.Unspecified);
        var endLocal = new DateTime(day.Year, day.Month, day.Day, _close, 0, 0, DateTimeKind.Unspecified);
        var slots = new List<DateTime>();
        for (var dt = startLocal; dt < endLocal; dt = dt.AddMinutes(_slotMinutes))
        {
            slots.Add(dt);
        }

        var busy = _store.Appointments
            .Where(a => a.BarberId == barberId && a.Status != "Cancelada" && DateOnly.FromDateTime(a.Start) == day)
            .Select(a => a.Start);

        return slots.Where(s => !busy.Contains(s) && s >= DateTime.Now.AddMinutes(30)); 
    }

    public IEnumerable<DateOnly> GetAvailableDays()
    {
        var today = DateOnly.FromDateTime(DateTime.Now);
        return Enumerable.Range(0, _daysAhead + 1).Select(d => today.AddDays(d));
    }

    public Appointment Book(Guid barberId, string clientName, string phone, string? email, DateTime start, List<Guid> serviceIds)
    {
        var client = _store.Clients.FirstOrDefault(c => c.Phone == phone);
        if (client is null)
        {
            client = new Client { FullName = clientName, Phone = phone, Email = email };
            _store.Clients.Add(client);
        }
        else
        {
            client.FullName = clientName;
            client.Email = email;
        }

        var ap = new Appointment
        {
            ClientId = client.Id,
            BarberId = barberId,
            Start = start,
            ServiceIds = serviceIds,
            Status = "Reservada"
        };
        _store.Appointments.Add(ap);
        _store.SaveAsync().GetAwaiter().GetResult();
        return ap;
    }

    public decimal CalculateTotal(List<Guid> serviceIds) =>
        _store.Services.Where(s => serviceIds.Contains(s.Id)).Sum(s => s.Price);

    public string FormatDOP(decimal amount) =>
        string.Format(new CultureInfo("es-DO"), "{0:C}", amount);
}
