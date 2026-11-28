using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Veterinaria.Abstracciones.Interfaces.DA;
using Veterinaria.Abstracciones.Interfaces.Flujo;
using Veterinaria.DA.Contexto;
using Veterinaria.DA.Repositorios;
using Veterinaria.Flujo.Flujos;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(opcionesJson => opcionesJson.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<VeterinariaContext>(opciones =>
    opciones.UseSqlServer(builder.Configuration.GetConnectionString("VeterinariaDB")));

builder.Services.AddScoped<IUsuarioDA, UsuarioDA>();
builder.Services.AddScoped<IClienteDA, ClienteDA>();
builder.Services.AddScoped<IMascotaDA, MascotaDA>();
builder.Services.AddScoped<IServicioDA, ServicioDA>();
builder.Services.AddScoped<ICitaDA, CitaDA>();

builder.Services.AddScoped<IUsuarioFlujo, UsuarioFlujo>();
builder.Services.AddScoped<IClienteFlujo, ClienteFlujo>();
builder.Services.AddScoped<IMascotaFlujo, MascotaFlujo>();
builder.Services.AddScoped<IServicioFlujo, ServicioFlujo>();
builder.Services.AddScoped<ICitaFlujo, CitaFlujo>();

var app = builder.Build();

using (var alcance = app.Services.CreateScope())
{
    var contexto = alcance.ServiceProvider.GetRequiredService<VeterinariaContext>();
    contexto.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
