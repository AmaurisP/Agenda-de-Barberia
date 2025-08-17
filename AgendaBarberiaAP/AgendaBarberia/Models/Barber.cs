namespace AgendaBarberia.Models
{
    public class Barber
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = "";
        public bool Active { get; set; } = true;
    }
}
