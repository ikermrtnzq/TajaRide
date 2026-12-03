using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Conexion con la base de datos de TajaRide
builder.Services.AddDbContext<TajaRideContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TajaRideDb")));

var app = builder.Build();
Console.WriteLine("Controladores detectados:");
foreach (var endpoint in app.Services.GetRequiredService<Microsoft.AspNetCore.Mvc.Infrastructure.IActionDescriptorCollectionProvider>().ActionDescriptors.Items){
    Console.WriteLine(endpoint.DisplayName);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()){
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
