namespace AgendaBarberia.Models
{
    public class Service
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = "";
        public decimal Price { get; set; } = 0m;
        public bool Active { get; set; } = true;
    }
}
