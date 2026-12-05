using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Veterinaria.Abstracciones.Modelos;
using Veterinaria.Web.ServiceGateway;

namespace Veterinaria.Web.Controllers;

[Authorize(Roles = "Administrador,Recepcionista")]
public class ServiciosController : Controller
{
    private readonly IServicioApiServicio _servicios;
    private readonly IMapper _mapper;

    public ServiciosController(IServicioApiServicio servicios, IMapper mapper)
    {
        _servicios = servicios;
        _mapper = mapper;
    }

    // GET /Servicios?buscar=vacuna&orden=precio
    public async Task<IActionResult> Index(string? buscar, string? orden)
    {
        var servicios = await _servicios.ListarAsync(buscar, orden);
        ViewData["Title"] = "Servicios";
        ViewData["Total"] = servicios.Count;
        ViewData["Buscar"] = buscar;
        return View(servicios);
    }

    // GET /Servicios/Create
    [Authorize(Roles = "Administrador")]
    public IActionResult Create()
    {
        ViewData["Title"] = "Nuevo servicio";
        return View(new ServicioRequest());
    }

    // POST /Servicios/Create
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Create([Bind("Nombre,Descripcion,Precio,DuracionMinutos")] ServicioRequest servicio)
    {
        if (ModelState.IsValid)
        {
            var (exito, mensaje) = await _servicios.AgregarAsync(servicio);
            if (exito)
            {
                TempData["Mensaje"] = mensaje;
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, mensaje);
        }

        ViewData["Title"] = "Nuevo servicio";
        return View(servicio);
    }

    // GET /Servicios/Edit/{id}
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Edit(int id)
    {
        var servicio = await _servicios.ObtenerAsync(id);
        if (servicio is null) return NotFound();

        ViewData["Title"] = "Editar servicio";
        ViewData["Id"] = id;
        return View(_mapper.Map<ServicioActualizarRequest>(servicio));
    }

    // POST /Servicios/Edit/{id}
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Edit(int id, ServicioActualizarRequest servicio)
    {
        if (ModelState.IsValid)
        {
            var (exito, mensaje) = await _servicios.EditarAsync(id, servicio);
            if (exito)
            {
                TempData["Mensaje"] = mensaje;
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, mensaje);
        }

        ViewData["Title"] = "Editar servicio";
        ViewData["Id"] = id;
        return View(servicio);
    }

    // GET /Servicios/Delete/{id}
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Delete(int id)
    {
        var servicio = await _servicios.ObtenerAsync(id);
        if (servicio is null) return NotFound();

        ViewData["Title"] = "Eliminar servicio";
        return View(servicio);
    }

    // POST /Servicios/Delete/{id}
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var (exito, mensaje) = await _servicios.EliminarAsync(id);
        if (!exito)
        {
            ModelState.AddModelError(string.Empty, mensaje);
            return await Delete(id);
        }

        TempData["Mensaje"] = mensaje;
        return RedirectToAction(nameof(Index));
    }
}
