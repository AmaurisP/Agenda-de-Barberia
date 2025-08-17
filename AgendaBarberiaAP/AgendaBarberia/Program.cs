using AgendaBarberia.Services;
using AgendaBarberia.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddSingleton<DataStore>();
builder.Services.AddSingleton<BookingService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

// Seed initial data
var store = app.Services.GetRequiredService<DataStore>();
await store.LoadAsync();

app.Run();
