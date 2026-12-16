using TajaRide.Api.Notificaciones;
using Microsoft.AspNetCore.Authentication;
using TajaRide.Api.Authentication;
using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Logging.AddFilter("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.Warning);
builder.Services.AddControllers();
builder.Services.AddAvisos();
builder.Services.AddHttpClient(TajamarHandler.Nombre, client =>
{
    client.BaseAddress = new Uri("https://apicharlasalumnostajamartesting2026.azurewebsites.net/");
    client.Timeout = TimeSpan.FromSeconds(15);
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    UseCookies = false, AllowAutoRedirect = false
});
builder.Services.AddAuthentication()
    .AddScheme<AuthenticationSchemeOptions, TajamarHandler>(TajamarHandler.Nombre, _ => { });
builder.Services.AddAuthorization();
builder.Services.AddOpenApi();

// Conexion con la base de datos de TajaRide
builder.Services.AddDbContext<TajaRideContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TajaRideDb")));

// Configuracion CORS para Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("Angular", policy =>
    {
        policy.WithOrigins(builder.Configuration["AngularOrigin"] ?? "http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod();
    });
});

var app = builder.Build();

Console.WriteLine("Controladores detectados:");
foreach (var endpoint in app.Services.GetRequiredService<Microsoft.AspNetCore.Mvc.Infrastructure.IActionDescriptorCollectionProvider>().ActionDescriptors.Items){
    Console.WriteLine(endpoint.DisplayName);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()){
    app.MapOpenApi();
}

app.UseRouting();

app.UseCors("Angular");

app.UseWebSockets();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<NotificationHub>("/hubs/notificaciones");

app.Run();
