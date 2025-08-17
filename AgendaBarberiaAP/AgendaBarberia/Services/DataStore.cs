using System.Text.Json;
using AgendaBarberia.Models;

namespace AgendaBarberia.Services;

public class DataStore
{
    private readonly string _basePath;
    private readonly JsonSerializerOptions _opts = new()
    {
        WriteIndented = true
    };

    public List<Service> Services { get; private set; } = new();
    public List<Barber> Barbers { get; private set; } = new();
    public List<Client> Clients { get; private set; } = new();
    public List<Appointment> Appointments { get; private set; } = new();

    public DataStore(IWebHostEnvironment env)
    {
        _basePath = Path.Combine(env.ContentRootPath, "App_Data");
        Directory.CreateDirectory(_basePath);
    }

    private string PathFor(string name) => Path.Combine(_basePath, $"{name}.json");

    public async Task LoadAsync()
    {
        Services = await ReadAsync<Service>("services") ?? new();
        Barbers = await ReadAsync<Barber>("barbers") ?? new();
        Clients = await ReadAsync<Client>("clients") ?? new();
        Appointments = await ReadAsync<Appointment>("appointments") ?? new();

        if (!Services.Any()) Seed();
        if (!Barbers.Any())
        {
            Barbers.AddRange(new []
            {
                new Barber { Name = "Carlos" },
                new Barber { Name = "Luis" },
                new Barber { Name = "Miguel" }
            });
        }
        await SaveAsync();
    }

    private void Seed()
    {
        Services.AddRange(new[]
        {
            new Service { Name = "Corte clásico", Price = 250m },
            new Service { Name = "Corte + Barba", Price = 400m },
            new Service { Name = "Fade (degradado)", Price = 300m },
            new Service { Name = "Barba (perfilado)", Price = 200m },
            new Service { Name = "Cejas", Price = 100m },
            new Service { Name = "Tinte/Color", Price = 600m },
            new Service { Name = "Diseño (líneas/figuras)", Price = 150m },
            new Service { Name = "Niños (hasta 12 años)", Price = 200m }
        });
    }

    public async Task SaveAsync()
    {
        await WriteAsync("services", Services);
        await WriteAsync("barbers", Barbers);
        await WriteAsync("clients", Clients);
        await WriteAsync("appointments", Appointments);
    }

    private async Task<List<T>?> ReadAsync<T>(string name)
    {
        var path = PathFor(name);
        if (!File.Exists(path)) return null;
        await using var fs = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<List<T>>(fs);
    }

    private async Task WriteAsync<T>(string name, List<T> data)
    {
        await using var fs = File.Create(PathFor(name));
        await JsonSerializer.SerializeAsync(fs, data, _opts);
    }
}
