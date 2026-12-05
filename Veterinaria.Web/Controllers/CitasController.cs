using System.Globalization;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Veterinaria.Abstracciones.Entidades;
using Veterinaria.Abstracciones.Modelos;
using Veterinaria.Web.Models;
using Veterinaria.Web.ServiceGateway;

namespace Veterinaria.Web.Controllers;

[Authorize]
public class CitasController : Controller
{
    private readonly ICitaApiServicio _citas;
    private readonly IMascotaApiServicio _mascotas;
    private readonly IUsuarioApiServicio _usuarios;
    private readonly IServicioApiServicio _servicios;
    private readonly IMapper _mapper;

    public CitasController(ICitaApiServicio citas, IMascotaApiServicio mascotas,
        IUsuarioApiServicio usuarios, IServicioApiServicio servicios, IMapper mapper)
    {
        _citas = citas;
        _mascotas = mascotas;
        _usuarios = usuarios;
        _servicios = servicios;
        _mapper = mapper;
    }

    // GET /Citas?fecha=2026-12-11&estado=Programada
    public async Task<IActionResult> Index(DateTime? fecha, string? estado)
    {
        var citas = await _citas.ListarAsync(fecha, estado);
        ViewData["Title"] = "Citas";
        ViewData["Total"] = citas.Count;
        ViewData["Fecha"] = fecha?.ToString("yyyy-MM-dd");
        ViewData["Estados"] = new SelectList(Enum.GetNames<EstadoCita>(), estado);
        return View(citas);
    }

    // GET /Citas/Agenda?fecha=2026-12-11
    public async Task<IActionResult> Agenda(DateTime? fecha)
    {
        var dia = fecha ?? DateTime.Today;
        ViewData["Title"] = "Agenda del día";
        ViewData["Fecha"] = dia.ToString("yyyy-MM-dd");
        return View(await _citas.AgendaAsync(dia));
    }

    // GET /Citas/Details/{id}
    public async Task<IActionResult> Details(Guid id)
    {
        var cita = await _citas.ObtenerAsync(id);
        if (cita is null) return NotFound();

        ViewData["Title"] = "Detalle de la cita";
        return View(cita);
    }

    // GET /Citas/Create
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Create()
    {
        await CargarListas();
        ViewData["Title"] = "Nueva cita";
        return View(new CitaRequest { FechaHora = DateTime.Today.AddDays(1).AddHours(9) });
    }

    // POST /Citas/Create
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Create(CitaRequest cita)
    {
        if (ModelState.IsValid)
        {
            var (exito, mensaje) = await _citas.AgregarAsync(cita);
            if (exito)
            {
                TempData["Mensaje"] = mensaje;
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, mensaje);
        }

        await CargarListas();
        ViewData["Title"] = "Nueva cita";
        return View(cita);
    }

    // GET /Citas/Edit/{id}
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var cita = await _citas.ObtenerAsync(id);
        if (cita is null) return NotFound();

        await CargarListas();
        ViewData["Title"] = "Editar cita";
        ViewData["Id"] = id;
        return View(_mapper.Map<CitaRequest>(cita));
    }

    // POST /Citas/Edit/{id}
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Edit(Guid id, CitaRequest cita)
    {
        if (ModelState.IsValid)
        {
            var (exito, mensaje) = await _citas.EditarAsync(id, cita);
            if (exito)
            {
                TempData["Mensaje"] = mensaje;
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, mensaje);
        }

        await CargarListas();
        ViewData["Title"] = "Editar cita";
        ViewData["Id"] = id;
        return View(cita);
    }

    // GET /Citas/Atender/{id}
    [Authorize(Roles = "Administrador,Veterinario")]
    public async Task<IActionResult> Atender(Guid id)
    {
        return await MostrarAtender(id, new AtenderRequest());
    }

    // POST /Citas/Atender/{id}
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Veterinario")]
    public async Task<IActionResult> Atender(Guid id, [Bind(Prefix = "Atencion")] AtenderRequest atencion)
    {
        if (ModelState.IsValid)
        {
            var (exito, mensaje) = await _citas.AtenderAsync(id, atencion);
            if (exito)
            {
                TempData["Mensaje"] = mensaje;
                return RedirectToAction(nameof(Details), new { id });
            }
            ModelState.AddModelError(string.Empty, mensaje);
        }

        return await MostrarAtender(id, atencion);
    }

    // GET /Citas/Cancelar/{id}
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Cancelar(Guid id)
    {
        var cita = await _citas.ObtenerAsync(id);
        if (cita is null) return NotFound();

        ViewData["Title"] = "Cancelar cita";
        return View(cita);
    }

    // POST /Citas/Cancelar/{id}
    [HttpPost, ActionName("Cancelar"), ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> CancelarConfirmado(Guid id)
    {
        var (exito, mensaje) = await _citas.CancelarAsync(id);
        if (!exito)
        {
            ModelState.AddModelError(string.Empty, mensaje);
            return await Cancelar(id);
        }

        TempData["Mensaje"] = mensaje;
        return RedirectToAction(nameof(Index));
    }

    // GET /Citas/ExportarCsv
    public async Task<IActionResult> ExportarCsv()
    {
        var citas = await _citas.ListarAsync(null, null);
        var sb = new StringBuilder();
        sb.AppendLine("Fecha,Mascota,Cliente,Servicio,Veterinario,Estado,Precio");
        foreach (var c in citas)
        {
            var mascota = c.Mascota.Replace("\"", "\"\"");
            var cliente = c.Cliente.Replace("\"", "\"\"");
            sb.AppendLine($"{c.FechaHora:yyyy-MM-dd HH:mm},\"{mascota}\",\"{cliente}\",\"{c.Servicio}\",\"{c.Veterinario}\",{c.Estado},{c.Precio.ToString(CultureInfo.InvariantCulture)}");
        }
        return File(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray(),
                    "text/csv", "citas.csv");
    }

    private async Task<IActionResult> MostrarAtender(Guid id, AtenderRequest atencion)
    {
        var cita = await _citas.ObtenerAsync(id);
        if (cita is null) return NotFound();

        ViewData["Title"] = "Atender cita";
        return View("Atender", new AtenderCitaViewModel { Cita = cita, Atencion = atencion });
    }

    private async Task CargarListas()
    {
        var mascotas = (await _mascotas.ListarAsync(null)).Where(m => m.Activa);
        var veterinarios = await _usuarios.VeterinariosAsync();
        var servicios = (await _servicios.ListarAsync(null, null)).Where(s => s.Activo);

        ViewData["Mascotas"] = new SelectList(mascotas, nameof(MascotaResponse.Id), nameof(MascotaResponse.Nombre), null, nameof(MascotaResponse.Cliente));
        ViewData["Veterinarios"] = new SelectList(veterinarios, nameof(UsuarioResponse.Id), nameof(UsuarioResponse.NombreCompleto));
        ViewData["Servicios"] = new SelectList(servicios, nameof(ServicioResponse.Id), nameof(ServicioResponse.Nombre));
    }
}
