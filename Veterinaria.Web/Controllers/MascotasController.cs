using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Veterinaria.Web.Models;
using Veterinaria.Web.ServiceGateway;

namespace Veterinaria.Web.Controllers;

[Authorize]
public class MascotasController : Controller
{
    private readonly IMascotaApi _mascotaApi;
    private readonly IClienteApi _clienteApi;

    public MascotasController(IMascotaApi mascotaApi, IClienteApi clienteApi)
    {
        _mascotaApi = mascotaApi;
        _clienteApi = clienteApi;
    }

    // GET: Mascotas?clienteId=5
    public async Task<IActionResult> Index(Guid? clienteId)
    {
        var respuesta = await _mascotaApi.ObtenerTodasAsync(clienteId);
        if (!respuesta.Exito)
            MostrarMensaje(false, respuesta.Mensaje);

        var respuestaClientes = await _clienteApi.ObtenerTodosAsync(null);
        ViewBag.Clientes = new SelectList(respuestaClientes.Datos ?? new List<Cliente>(), "Id", "NombreCompleto", clienteId);
        return View(respuesta.Datos ?? new List<Mascota>());
    }

    // GET: Mascotas/Details/5
    public async Task<IActionResult> Details(Guid id)
    {
        var respuesta = await _mascotaApi.ObtenerAsync(id);
        if (!respuesta.Exito || respuesta.Datos == null)
        {
            MostrarMensaje(false, respuesta.Mensaje);
            return RedirectToAction(nameof(Index));
        }

        var respuestaHistorial = await _mascotaApi.ObtenerHistorialAsync(id);
        if (!respuestaHistorial.Exito)
            MostrarMensaje(false, respuestaHistorial.Mensaje);

        var detalle = new MascotaDetalle
        {
            Mascota = respuesta.Datos,
            Historial = respuestaHistorial.Datos ?? new List<HistorialMascota>()
        };
        return View(detalle);
    }

    // GET: Mascotas/Create?clienteId=5
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Create(Guid? clienteId)
    {
        await CargarListas();
        return View(new MascotaFormulario { ClienteId = clienteId });
    }

    // POST: Mascotas/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Create(MascotaFormulario mascota)
    {
        if (ModelState.IsValid)
        {
            var respuesta = await _mascotaApi.AgregarAsync(mascota);
            if (respuesta.Exito)
            {
                MostrarMensaje(true, "Mascota registrada correctamente");
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, respuesta.Mensaje);
        }

        await CargarListas();
        return View(mascota);
    }

    // GET: Mascotas/Edit/5
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var respuesta = await _mascotaApi.ObtenerAsync(id);
        if (!respuesta.Exito || respuesta.Datos == null)
        {
            MostrarMensaje(false, respuesta.Mensaje);
            return RedirectToAction(nameof(Index));
        }

        var mascota = new MascotaFormulario
        {
            ClienteId = respuesta.Datos.ClienteId,
            EspecieId = respuesta.Datos.EspecieId,
            Nombre = respuesta.Datos.Nombre,
            Raza = respuesta.Datos.Raza,
            Sexo = respuesta.Datos.Sexo,
            FechaNacimiento = respuesta.Datos.FechaNacimiento,
            Peso = respuesta.Datos.Peso,
            Activa = respuesta.Datos.Activa
        };

        await CargarListas();
        ViewData["Id"] = id;
        return View(mascota);
    }

    // POST: Mascotas/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Edit(Guid id, MascotaFormulario mascota)
    {
        if (ModelState.IsValid)
        {
            var respuesta = await _mascotaApi.EditarAsync(id, mascota);
            if (respuesta.Exito)
            {
                MostrarMensaje(true, "Mascota actualizada correctamente");
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, respuesta.Mensaje);
        }

        await CargarListas();
        ViewData["Id"] = id;
        return View(mascota);
    }

    // GET: Mascotas/Delete/5
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var respuesta = await _mascotaApi.ObtenerAsync(id);
        if (!respuesta.Exito || respuesta.Datos == null)
        {
            MostrarMensaje(false, respuesta.Mensaje);
            return RedirectToAction(nameof(Index));
        }

        return View(respuesta.Datos);
    }

    // POST: Mascotas/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var respuesta = await _mascotaApi.EliminarAsync(id);
        if (respuesta.Exito)
            MostrarMensaje(true, "Mascota eliminada correctamente");
        else
            MostrarMensaje(false, respuesta.Mensaje);

        return RedirectToAction(nameof(Index));
    }

    private async Task CargarListas()
    {
        var respuestaClientes = await _clienteApi.ObtenerTodosAsync(null);
        var respuestaEspecies = await _mascotaApi.ObtenerEspeciesAsync();

        if (!respuestaClientes.Exito)
            MostrarMensaje(false, respuestaClientes.Mensaje);

        var clientes = respuestaClientes.Datos ?? new List<Cliente>();
        var especies = respuestaEspecies.Datos ?? new List<Especie>();

        ViewBag.Clientes = new SelectList(clientes.Where(x => x.Activo), "Id", "NombreCompleto");
        ViewBag.Especies = new SelectList(especies, "Id", "Nombre");
    }

    private void MostrarMensaje(bool fueExitoso, string texto)
    {
        TempData["Mensaje"] = texto;
        TempData["TipoMensaje"] = fueExitoso ? "success" : "danger";
    }
}
