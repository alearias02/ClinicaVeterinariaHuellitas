using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Veterinaria.Web.Models;
using Veterinaria.Web.ServiceGateway;

namespace Veterinaria.Web.Controllers;

[Authorize(Roles = "Administrador,Recepcionista")]
public class ServiciosController : Controller
{
    private readonly IServicioApi _servicioApi;

    public ServiciosController(IServicioApi servicioApi)
    {
        _servicioApi = servicioApi;
    }

    // GET: Servicios
    public async Task<IActionResult> Index()
    {
        var respuesta = await _servicioApi.ObtenerTodosAsync();
        if (!respuesta.Exito)
            MostrarMensaje(false, respuesta.Mensaje);

        return View(respuesta.Datos ?? new List<Servicio>());
    }

    // GET: Servicios/Create
    [Authorize(Roles = "Administrador")]
    public IActionResult Create()
    {
        return View(new ServicioFormulario());
    }

    // POST: Servicios/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Create(ServicioFormulario servicio)
    {
        if (!ModelState.IsValid)
            return View(servicio);

        var respuesta = await _servicioApi.AgregarAsync(servicio);
        if (!respuesta.Exito)
        {
            ModelState.AddModelError(string.Empty, respuesta.Mensaje);
            return View(servicio);
        }

        MostrarMensaje(true, "Servicio registrado correctamente");
        return RedirectToAction(nameof(Index));
    }

    // GET: Servicios/Edit/5
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Edit(int id)
    {
        var respuesta = await _servicioApi.ObtenerAsync(id);
        if (!respuesta.Exito || respuesta.Datos == null)
        {
            MostrarMensaje(false, respuesta.Mensaje);
            return RedirectToAction(nameof(Index));
        }

        var servicio = new ServicioFormulario
        {
            Nombre = respuesta.Datos.Nombre,
            Descripcion = respuesta.Datos.Descripcion,
            Precio = respuesta.Datos.Precio,
            DuracionMinutos = respuesta.Datos.DuracionMinutos,
            Activo = respuesta.Datos.Activo
        };

        ViewData["Id"] = id;
        return View(servicio);
    }

    // POST: Servicios/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Edit(int id, ServicioFormulario servicio)
    {
        ViewData["Id"] = id;
        if (!ModelState.IsValid)
            return View(servicio);

        var respuesta = await _servicioApi.EditarAsync(id, servicio);
        if (!respuesta.Exito)
        {
            ModelState.AddModelError(string.Empty, respuesta.Mensaje);
            return View(servicio);
        }

        MostrarMensaje(true, "Servicio actualizado correctamente");
        return RedirectToAction(nameof(Index));
    }

    // GET: Servicios/Delete/5
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Delete(int id)
    {
        var respuesta = await _servicioApi.ObtenerAsync(id);
        if (!respuesta.Exito || respuesta.Datos == null)
        {
            MostrarMensaje(false, respuesta.Mensaje);
            return RedirectToAction(nameof(Index));
        }

        return View(respuesta.Datos);
    }

    // POST: Servicios/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var respuesta = await _servicioApi.EliminarAsync(id);
        if (respuesta.Exito)
            MostrarMensaje(true, "Servicio eliminado correctamente");
        else
            MostrarMensaje(false, respuesta.Mensaje);

        return RedirectToAction(nameof(Index));
    }

    private void MostrarMensaje(bool fueExitoso, string texto)
    {
        TempData["Mensaje"] = texto;
        TempData["TipoMensaje"] = fueExitoso ? "success" : "danger";
    }
}
