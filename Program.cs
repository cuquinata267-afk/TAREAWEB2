using Microsoft.EntityFrameworkCore;
using PaginasRazorDB.Data;
using PaginasRazorDB.Interfaces;
using PaginasRazorDB.Seeders;
using System;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<TareaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// Registrar el servicio de inicialización de la base de datos
// Seeder debe ser una clase normal que implementa IDbInitializer
builder.Services.AddScoped<IDbInitializer, TareaSeeder>();


// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Llama al método de inicialización de la base de datos
SeedDatabase();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();


void SeedDatabase()
{
    // Crear un nuevo scope para resolver el servicio IDbInitializer
    using (var scope = app.Services.CreateScope())
    {
        var initializer = scope.ServiceProvider.GetRequiredService<IDbInitializer>();
        // Llama al método Initialize en la instancia de Seeder
        initializer.Initialize(scope.ServiceProvider);
    }
}
