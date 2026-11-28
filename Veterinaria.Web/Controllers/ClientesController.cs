using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Veterinaria.Web.Models;
using Veterinaria.Web.ServiceGateway;

namespace Veterinaria.Web.Controllers;

[Authorize]
public class ClientesController : Controller
{
    private readonly IClienteApi _clienteApi;

    public ClientesController(IClienteApi clienteApi)
    {
        _clienteApi = clienteApi;
    }

    // GET: Clientes?buscar=ana
    public async Task<IActionResult> Index(string? buscar)
    {
        var respuesta = await _clienteApi.ObtenerTodosAsync(buscar);
        if (!respuesta.Exito)
            MostrarMensaje(false, respuesta.Mensaje);

        ViewBag.Buscar = buscar;
        return View(respuesta.Datos ?? new List<Cliente>());
    }

    // GET: Clientes/Details/5
    public async Task<IActionResult> Details(Guid id)
    {
        var respuesta = await _clienteApi.ObtenerAsync(id);
        if (!respuesta.Exito || respuesta.Datos == null)
        {
            MostrarMensaje(false, respuesta.Mensaje);
            return RedirectToAction(nameof(Index));
        }

        var respuestaMascotas = await _clienteApi.ObtenerMascotasAsync(id);
        if (!respuestaMascotas.Exito)
            MostrarMensaje(false, respuestaMascotas.Mensaje);

        var detalle = new ClienteDetalle
        {
            Cliente = respuesta.Datos,
            Mascotas = respuestaMascotas.Datos ?? new List<Mascota>()
        };
        return View(detalle);
    }

    // GET: Clientes/Create
    [Authorize(Roles = "Administrador,Recepcionista")]
    public IActionResult Create()
    {
        return View(new ClienteFormulario());
    }

    // POST: Clientes/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Create(ClienteFormulario cliente)
    {
        if (!ModelState.IsValid)
            return View(cliente);

        var respuesta = await _clienteApi.AgregarAsync(cliente);
        if (!respuesta.Exito)
        {
            ModelState.AddModelError(string.Empty, respuesta.Mensaje);
            return View(cliente);
        }

        MostrarMensaje(true, "Cliente registrado correctamente");
        return RedirectToAction(nameof(Index));
    }

    // GET: Clientes/Edit/5
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var respuesta = await _clienteApi.ObtenerAsync(id);
        if (!respuesta.Exito || respuesta.Datos == null)
        {
            MostrarMensaje(false, respuesta.Mensaje);
            return RedirectToAction(nameof(Index));
        }

        var cliente = new ClienteFormulario
        {
            Identificacion = respuesta.Datos.Identificacion,
            Nombre = respuesta.Datos.Nombre,
            Apellidos = respuesta.Datos.Apellidos,
            Telefono = respuesta.Datos.Telefono,
            Correo = respuesta.Datos.Correo,
            Direccion = respuesta.Datos.Direccion,
            Activo = respuesta.Datos.Activo
        };

        ViewData["Id"] = id;
        return View(cliente);
    }

    // POST: Clientes/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Edit(Guid id, ClienteFormulario cliente)
    {
        ViewData["Id"] = id;
        if (!ModelState.IsValid)
            return View(cliente);

        var respuesta = await _clienteApi.EditarAsync(id, cliente);
        if (!respuesta.Exito)
        {
            ModelState.AddModelError(string.Empty, respuesta.Mensaje);
            return View(cliente);
        }

        MostrarMensaje(true, "Cliente actualizado correctamente");
        return RedirectToAction(nameof(Index));
    }

    // GET: Clientes/Delete/5
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var respuesta = await _clienteApi.ObtenerAsync(id);
        if (!respuesta.Exito || respuesta.Datos == null)
        {
            MostrarMensaje(false, respuesta.Mensaje);
            return RedirectToAction(nameof(Index));
        }

        return View(respuesta.Datos);
    }

    // POST: Clientes/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var respuesta = await _clienteApi.EliminarAsync(id);
        if (respuesta.Exito)
            MostrarMensaje(true, "Cliente eliminado correctamente");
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
