using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Veterinaria.Abstracciones.Modelos;
using Veterinaria.Web.ServiceGateway;

namespace Veterinaria.Web.Controllers;

public class CuentaController : Controller
{
    private readonly IUsuarioApiServicio _usuarios;
    private readonly ILogger<CuentaController> _logger;

    public CuentaController(IUsuarioApiServicio usuarios, ILogger<CuentaController> logger)
    {
        _usuarios = usuarios;
        _logger = logger;
    }

    // GET /Cuenta/Login
    public IActionResult Login()
    {
        ViewData["Title"] = "Iniciar sesión";
        return View(new LoginRequest());
    }

    // POST /Cuenta/Login
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginRequest login)
    {
        ViewData["Title"] = "Iniciar sesión";
        if (!ModelState.IsValid)
            return View(login);

        try
        {
            var usuario = await _usuarios.LoginAsync(login);
            if (usuario is null)
            {
                ModelState.AddModelError(string.Empty, "Correo o contraseña incorrectos");
                return View(login);
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new(ClaimTypes.Name, usuario.NombreCompleto),
                new(ClaimTypes.Role, usuario.Rol)
            };
            var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(new ClaimsPrincipal(identidad));
            return RedirectToAction("Index", "Home");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "No se pudo conectar con la API");
            ModelState.AddModelError(string.Empty, "No se pudo conectar con la API. Revise que esté en ejecución.");
            return View(login);
        }
    }

    // POST /Cuenta/Logout
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    // GET /Cuenta/AccesoDenegado
    public IActionResult AccesoDenegado()
    {
        ViewData["Title"] = "Acceso denegado";
        return View();
    }
}
