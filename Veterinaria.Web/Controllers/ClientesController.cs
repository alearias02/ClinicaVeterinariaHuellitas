using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Veterinaria.Abstracciones.Modelos;
using Veterinaria.Web.Models;
using Veterinaria.Web.ServiceGateway;

namespace Veterinaria.Web.Controllers;

[Authorize]
public class ClientesController : Controller
{
    private readonly IClienteApiServicio _clientes;
    private readonly IMapper _mapper;

    public ClientesController(IClienteApiServicio clientes, IMapper mapper)
    {
        _clientes = clientes;
        _mapper = mapper;
    }

    // GET /Clientes?buscar=ana
    public async Task<IActionResult> Index(string? buscar)
    {
        var clientes = await _clientes.ListarAsync(buscar);
        ViewData["Title"] = "Clientes";
        ViewData["Total"] = clientes.Count;
        ViewData["Buscar"] = buscar;
        return View(clientes);
    }

    // GET /Clientes/Details/{id}
    public async Task<IActionResult> Details(Guid id, [FromServices] IMascotaApiServicio mascotas)
    {
        var cliente = await _clientes.ObtenerAsync(id);
        if (cliente is null) return NotFound();

        ViewData["Title"] = cliente.NombreCompleto;
        return View(new DetalleClienteViewModel { Cliente = cliente, Mascotas = await mascotas.ListarAsync(id) });
    }

    // GET /Clientes/Create
    [Authorize(Roles = "Administrador,Recepcionista")]
    public IActionResult Create()
    {
        ViewData["Title"] = "Nuevo cliente";
        return View(new ClienteRequest());
    }

    // POST /Clientes/Create
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Create(ClienteRequest cliente)
    {
        if (ModelState.IsValid)
        {
            var (exito, mensaje) = await _clientes.AgregarAsync(cliente);
            if (exito)
            {
                TempData["Mensaje"] = mensaje;
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, mensaje);
        }

        ViewData["Title"] = "Nuevo cliente";
        return View(cliente);
    }

    // GET /Clientes/Edit/{id}
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var cliente = await _clientes.ObtenerAsync(id);
        if (cliente is null) return NotFound();

        ViewData["Title"] = "Editar cliente";
        ViewData["Id"] = id;
        return View(_mapper.Map<ClienteActualizarRequest>(cliente));
    }

    // POST /Clientes/Edit/{id}
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Edit(Guid id, ClienteActualizarRequest cliente)
    {
        if (ModelState.IsValid)
        {
            var (exito, mensaje) = await _clientes.EditarAsync(id, cliente);
            if (exito)
            {
                TempData["Mensaje"] = mensaje;
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, mensaje);
        }

        ViewData["Title"] = "Editar cliente";
        ViewData["Id"] = id;
        return View(cliente);
    }

    // GET /Clientes/Delete/{id}
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var cliente = await _clientes.ObtenerAsync(id);
        if (cliente is null) return NotFound();

        ViewData["Title"] = "Eliminar cliente";
        return View(cliente);
    }

    // POST /Clientes/Delete/{id}
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var (exito, mensaje) = await _clientes.EliminarAsync(id);
        if (!exito)
        {
            ModelState.AddModelError(string.Empty, mensaje);
            return await Delete(id);
        }

        TempData["Mensaje"] = mensaje;
        return RedirectToAction(nameof(Index));
    }
}
