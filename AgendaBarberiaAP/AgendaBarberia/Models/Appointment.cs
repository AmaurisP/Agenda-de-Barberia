namespace AgendaBarberia.Models
{
    public class Appointment
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ClientId { get; set; }
        public Guid BarberId { get; set; }
        public DateTime Start { get; set; }
        public int DurationMinutes { get; set; } = 30;
        public List<Guid> ServiceIds { get; set; } = new();
        public string Status { get; set; } = "Reservada"; 
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string ConfirmationCode { get; set; } = Guid.NewGuid().ToString("N")[..8].ToUpper();
    }
}
