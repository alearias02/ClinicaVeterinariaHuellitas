using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Veterinaria.Web.ServiceGateway;
using Veterinaria.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

void ConfigurarApi(HttpClient client)
{
    var baseUrl = builder.Configuration["Api:UrlBase"];
    if (string.IsNullOrEmpty(baseUrl))
        throw new InvalidOperationException("La configuración 'Api:UrlBase' no está configurada.");

    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(15);
}

builder.Services.AddHttpClient<IUsuarioApiServicio, UsuarioApiServicio>(ConfigurarApi);
builder.Services.AddHttpClient<IClienteApiServicio, ClienteApiServicio>(ConfigurarApi);
builder.Services.AddHttpClient<IMascotaApiServicio, MascotaApiServicio>(ConfigurarApi);
builder.Services.AddHttpClient<IServicioApiServicio, ServicioApiServicio>(ConfigurarApi);
builder.Services.AddHttpClient<ICitaApiServicio, CitaApiServicio>(ConfigurarApi);

builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddSingleton<IContadorVisitas, ContadorVisitas>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Cuenta/Login";
        o.AccessDeniedPath = "/Cuenta/AccesoDenegado";
        o.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-US");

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
