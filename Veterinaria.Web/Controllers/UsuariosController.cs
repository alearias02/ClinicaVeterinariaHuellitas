using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Veterinaria.Web.Models;
using Veterinaria.Web.ServiceGateway;

namespace Veterinaria.Web.Controllers;

[Authorize(Roles = "Administrador")]
public class UsuariosController : Controller
{
    private readonly IUsuarioApi _usuarioApi;

    public UsuariosController(IUsuarioApi usuarioApi)
    {
        _usuarioApi = usuarioApi;
    }

    // GET: Usuarios
    public async Task<IActionResult> Index()
    {
        var respuesta = await _usuarioApi.ObtenerTodosAsync();
        if (!respuesta.Exito)
            MostrarMensaje(false, respuesta.Mensaje);

        return View(respuesta.Datos ?? new List<Usuario>());
    }

    // GET: Usuarios/Create
    public async Task<IActionResult> Create()
    {
        await CargarRoles();
        return View(new UsuarioFormulario());
    }

    // POST: Usuarios/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UsuarioFormulario usuario)
    {
        if (ModelState.IsValid)
        {
            var respuesta = await _usuarioApi.AgregarAsync(usuario);
            if (respuesta.Exito)
            {
                MostrarMensaje(true, "Usuario registrado correctamente");
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, respuesta.Mensaje);
        }

        await CargarRoles();
        return View(usuario);
    }

    // GET: Usuarios/Edit/5
    public async Task<IActionResult> Edit(Guid id)
    {
        var respuesta = await _usuarioApi.ObtenerAsync(id);
        if (!respuesta.Exito || respuesta.Datos == null)
        {
            MostrarMensaje(false, respuesta.Mensaje);
            return RedirectToAction(nameof(Index));
        }

        var usuario = new UsuarioEditarFormulario
        {
            NombreCompleto = respuesta.Datos.NombreCompleto,
            Correo = respuesta.Datos.Correo,
            RolId = respuesta.Datos.RolId,
            Activo = respuesta.Datos.Activo
        };

        await CargarRoles();
        ViewData["Id"] = id;
        return View(usuario);
    }

    // POST: Usuarios/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, UsuarioEditarFormulario usuario)
    {
        if (ModelState.IsValid)
        {
            var respuesta = await _usuarioApi.EditarAsync(id, usuario);
            if (respuesta.Exito)
            {
                MostrarMensaje(true, "Usuario actualizado correctamente");
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, respuesta.Mensaje);
        }

        await CargarRoles();
        ViewData["Id"] = id;
        return View(usuario);
    }

    private async Task CargarRoles()
    {
        var respuestaRoles = await _usuarioApi.ObtenerRolesAsync();
        if (!respuestaRoles.Exito)
            MostrarMensaje(false, respuestaRoles.Mensaje);

        ViewBag.Roles = new SelectList(respuestaRoles.Datos ?? new List<Rol>(), "Id", "Nombre");
    }

    private void MostrarMensaje(bool fueExitoso, string texto)
    {
        TempData["Mensaje"] = texto;
        TempData["TipoMensaje"] = fueExitoso ? "success" : "danger";
    }
}
