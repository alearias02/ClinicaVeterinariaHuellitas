using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Veterinaria.Web.ServiceGateway;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var urlBaseApi = builder.Configuration["Api:UrlBase"];
if (string.IsNullOrEmpty(urlBaseApi))
{
    throw new InvalidOperationException("La configuración 'Api:UrlBase' no está configurada.");
}

builder.Services.AddHttpClient<IUsuarioApi, UsuarioApi>(cliente =>
{
    cliente.BaseAddress = new Uri(urlBaseApi);
    cliente.Timeout = TimeSpan.FromSeconds(15);
});

builder.Services.AddHttpClient<IClienteApi, ClienteApi>(cliente =>
{
    cliente.BaseAddress = new Uri(urlBaseApi);
    cliente.Timeout = TimeSpan.FromSeconds(15);
});

builder.Services.AddHttpClient<IMascotaApi, MascotaApi>(cliente =>
{
    cliente.BaseAddress = new Uri(urlBaseApi);
    cliente.Timeout = TimeSpan.FromSeconds(15);
});

builder.Services.AddHttpClient<IServicioApi, ServicioApi>(cliente =>
{
    cliente.BaseAddress = new Uri(urlBaseApi);
    cliente.Timeout = TimeSpan.FromSeconds(15);
});

builder.Services.AddHttpClient<ICitaApi, CitaApi>(cliente =>
{
    cliente.BaseAddress = new Uri(urlBaseApi);
    cliente.Timeout = TimeSpan.FromSeconds(15);
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opciones =>
    {
        opciones.LoginPath = "/Cuenta/Login";
        opciones.LogoutPath = "/Cuenta/Logout";
        opciones.AccessDeniedPath = "/Cuenta/AccesoDenegado";
        opciones.ExpireTimeSpan = TimeSpan.FromHours(8);
        opciones.SlidingExpiration = true;
    });

var cultura = new CultureInfo("en-US");
CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.DefaultThreadCurrentUICulture = cultura;

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
