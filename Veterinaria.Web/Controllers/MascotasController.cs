using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Veterinaria.Abstracciones.Modelos;
using Veterinaria.Web.Models;
using Veterinaria.Web.ServiceGateway;

namespace Veterinaria.Web.Controllers;

[Authorize]
public class MascotasController : Controller
{
    private readonly IMascotaApiServicio _mascotas;
    private readonly IClienteApiServicio _clientes;
    private readonly IMapper _mapper;

    public MascotasController(IMascotaApiServicio mascotas, IClienteApiServicio clientes, IMapper mapper)
    {
        _mascotas = mascotas;
        _clientes = clientes;
        _mapper = mapper;
    }

    // GET /Mascotas?clienteId={id}
    public async Task<IActionResult> Index(Guid? clienteId)
    {
        var mascotas = await _mascotas.ListarAsync(clienteId);
        await CargarListas(clienteId);
        ViewData["Title"] = "Mascotas";
        ViewData["Total"] = mascotas.Count;
        return View(mascotas);
    }

    // GET /Mascotas/Details/{id}
    public async Task<IActionResult> Details(Guid id)
    {
        var mascota = await _mascotas.ObtenerAsync(id);
        if (mascota is null) return NotFound();

        ViewData["Title"] = mascota.Nombre;
        return View(new DetalleMascotaViewModel { Mascota = mascota, Historial = await _mascotas.HistorialAsync(id) });
    }

    // GET /Mascotas/Create?clienteId={id}
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Create(Guid? clienteId)
    {
        await CargarListas(clienteId);
        ViewData["Title"] = "Nueva mascota";
        return View(new MascotaRequest { ClienteId = clienteId ?? Guid.Empty });
    }

    // POST /Mascotas/Create
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Create(MascotaRequest mascota)
    {
        if (ModelState.IsValid)
        {
            var (exito, mensaje) = await _mascotas.AgregarAsync(mascota);
            if (exito)
            {
                TempData["Mensaje"] = mensaje;
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, mensaje);
        }

        await CargarListas(mascota.ClienteId);
        ViewData["Title"] = "Nueva mascota";
        return View(mascota);
    }

    // GET /Mascotas/Edit/{id}
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var mascota = await _mascotas.ObtenerAsync(id);
        if (mascota is null) return NotFound();

        await CargarListas(mascota.ClienteId);
        ViewData["Title"] = "Editar mascota";
        ViewData["Id"] = id;
        return View(_mapper.Map<MascotaActualizarRequest>(mascota));
    }

    // POST /Mascotas/Edit/{id}
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Edit(Guid id, MascotaActualizarRequest mascota)
    {
        if (ModelState.IsValid)
        {
            var (exito, mensaje) = await _mascotas.EditarAsync(id, mascota);
            if (exito)
            {
                TempData["Mensaje"] = mensaje;
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, mensaje);
        }

        await CargarListas(mascota.ClienteId);
        ViewData["Title"] = "Editar mascota";
        ViewData["Id"] = id;
        return View(mascota);
    }

    // GET /Mascotas/Delete/{id}
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var mascota = await _mascotas.ObtenerAsync(id);
        if (mascota is null) return NotFound();

        ViewData["Title"] = "Eliminar mascota";
        return View(mascota);
    }

    // POST /Mascotas/Delete/{id}
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var (exito, mensaje) = await _mascotas.EliminarAsync(id);
        if (!exito)
        {
            ModelState.AddModelError(string.Empty, mensaje);
            return await Delete(id);
        }

        TempData["Mensaje"] = mensaje;
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarListas(Guid? clienteId = null)
    {
        var clientes = await _clientes.ListarAsync(null);
        var especies = await _mascotas.EspeciesAsync();
        ViewData["Clientes"] = new SelectList(clientes, nameof(ClienteResponse.Id), nameof(ClienteResponse.NombreCompleto), clienteId);
        ViewData["Especies"] = new SelectList(especies, nameof(EspecieResponse.Id), nameof(EspecieResponse.Nombre));
    }
}
