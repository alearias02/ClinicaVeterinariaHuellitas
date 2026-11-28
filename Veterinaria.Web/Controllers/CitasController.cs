using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Veterinaria.Web.Models;
using Veterinaria.Web.ServiceGateway;

namespace Veterinaria.Web.Controllers;

[Authorize]
public class CitasController : Controller
{
    private readonly ICitaApi _citaApi;
    private readonly IMascotaApi _mascotaApi;
    private readonly IUsuarioApi _usuarioApi;
    private readonly IServicioApi _servicioApi;

    public CitasController(ICitaApi citaApi, IMascotaApi mascotaApi, IUsuarioApi usuarioApi, IServicioApi servicioApi)
    {
        _citaApi = citaApi;
        _mascotaApi = mascotaApi;
        _usuarioApi = usuarioApi;
        _servicioApi = servicioApi;
    }

    // GET: Citas?fecha=2026-12-01&estado=Programada
    public async Task<IActionResult> Index(DateTime? fecha, string? estado)
    {
        var respuesta = await _citaApi.ObtenerTodasAsync(fecha, estado);
        if (!respuesta.Exito)
            MostrarMensaje(false, respuesta.Mensaje);

        ViewBag.Fecha = fecha?.ToString("yyyy-MM-dd");
        ViewBag.Estados = new SelectList(new List<string> { "Programada", "Atendida", "Cancelada" }, estado);
        return View(respuesta.Datos ?? new List<Cita>());
    }

    // GET: Citas/Agenda?fecha=2026-12-01
    public async Task<IActionResult> Agenda(DateTime? fecha)
    {
        var fechaAgenda = fecha ?? DateTime.Today;
        var respuesta = await _citaApi.ObtenerAgendaAsync(fechaAgenda);
        if (!respuesta.Exito)
            MostrarMensaje(false, respuesta.Mensaje);

        ViewBag.Fecha = fechaAgenda;
        return View(respuesta.Datos ?? new List<AgendaCita>());
    }

    // GET: Citas/Details/5
    public async Task<IActionResult> Details(Guid id)
    {
        var respuesta = await _citaApi.ObtenerAsync(id);
        if (!respuesta.Exito || respuesta.Datos == null)
        {
            MostrarMensaje(false, respuesta.Mensaje);
            return RedirectToAction(nameof(Index));
        }

        return View(respuesta.Datos);
    }

    // GET: Citas/Create
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Create()
    {
        await CargarListas();
        return View(new CitaFormulario { FechaHora = DateTime.Today.AddDays(1).AddHours(9) });
    }

    // POST: Citas/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Create(CitaFormulario cita)
    {
        if (ModelState.IsValid)
        {
            var respuesta = await _citaApi.AgregarAsync(cita);
            if (respuesta.Exito)
            {
                MostrarMensaje(true, "Cita programada correctamente");
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, respuesta.Mensaje);
        }

        await CargarListas();
        return View(cita);
    }

    // GET: Citas/Edit/5
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var respuesta = await _citaApi.ObtenerAsync(id);
        if (!respuesta.Exito || respuesta.Datos == null)
        {
            MostrarMensaje(false, respuesta.Mensaje);
            return RedirectToAction(nameof(Index));
        }

        if (respuesta.Datos.Estado != "Programada")
        {
            MostrarMensaje(false, "Solo se pueden editar citas programadas");
            return RedirectToAction(nameof(Details), new { id });
        }

        var cita = new CitaFormulario
        {
            MascotaId = respuesta.Datos.MascotaId,
            VeterinarioId = respuesta.Datos.VeterinarioId,
            ServicioId = respuesta.Datos.ServicioId,
            FechaHora = respuesta.Datos.FechaHora,
            Motivo = respuesta.Datos.Motivo
        };

        await CargarListas();
        ViewData["Id"] = id;
        return View(cita);
    }

    // POST: Citas/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Edit(Guid id, CitaFormulario cita)
    {
        if (ModelState.IsValid)
        {
            var respuesta = await _citaApi.EditarAsync(id, cita);
            if (respuesta.Exito)
            {
                MostrarMensaje(true, "Cita actualizada correctamente");
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, respuesta.Mensaje);
        }

        await CargarListas();
        ViewData["Id"] = id;
        return View(cita);
    }

    // GET: Citas/Atender/5
    [Authorize(Roles = "Administrador,Veterinario")]
    public async Task<IActionResult> Atender(Guid id)
    {
        var respuesta = await _citaApi.ObtenerAsync(id);
        if (!respuesta.Exito || respuesta.Datos == null)
        {
            MostrarMensaje(false, respuesta.Mensaje);
            return RedirectToAction(nameof(Index));
        }

        if (respuesta.Datos.Estado != "Programada")
        {
            MostrarMensaje(false, "Solo se pueden atender citas programadas");
            return RedirectToAction(nameof(Details), new { id });
        }

        ViewBag.Cita = respuesta.Datos;
        return View(new AtenderFormulario());
    }

    // POST: Citas/Atender/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Veterinario")]
    public async Task<IActionResult> Atender(Guid id, AtenderFormulario atender)
    {
        if (ModelState.IsValid)
        {
            var respuesta = await _citaApi.AtenderAsync(id, atender);
            if (respuesta.Exito)
            {
                MostrarMensaje(true, "La cita se marcó como atendida");
                return RedirectToAction(nameof(Details), new { id });
            }

            ModelState.AddModelError(string.Empty, respuesta.Mensaje);
        }

        var respuestaCita = await _citaApi.ObtenerAsync(id);
        if (!respuestaCita.Exito || respuestaCita.Datos == null)
        {
            MostrarMensaje(false, respuestaCita.Mensaje);
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Cita = respuestaCita.Datos;
        return View(atender);
    }

    // GET: Citas/Cancelar/5
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Cancelar(Guid id)
    {
        var respuesta = await _citaApi.ObtenerAsync(id);
        if (!respuesta.Exito || respuesta.Datos == null)
        {
            MostrarMensaje(false, respuesta.Mensaje);
            return RedirectToAction(nameof(Index));
        }

        if (respuesta.Datos.Estado != "Programada")
        {
            MostrarMensaje(false, "Solo se pueden cancelar citas programadas");
            return RedirectToAction(nameof(Details), new { id });
        }

        return View(respuesta.Datos);
    }

    // POST: Citas/Cancelar/5
    [HttpPost, ActionName("Cancelar")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> CancelarConfirmado(Guid id)
    {
        var respuesta = await _citaApi.CancelarAsync(id);
        if (respuesta.Exito)
            MostrarMensaje(true, "Cita cancelada correctamente");
        else
            MostrarMensaje(false, respuesta.Mensaje);

        return RedirectToAction(nameof(Index));
    }

    private async Task CargarListas()
    {
        var respuestaMascotas = await _mascotaApi.ObtenerTodasAsync(null);
        var respuestaVeterinarios = await _usuarioApi.ObtenerVeterinariosAsync();
        var respuestaServicios = await _servicioApi.ObtenerTodosAsync();

        if (!respuestaMascotas.Exito)
            MostrarMensaje(false, respuestaMascotas.Mensaje);

        var mascotas = (respuestaMascotas.Datos ?? new List<Mascota>())
            .Where(x => x.Activa)
            .Select(x => new { x.Id, Texto = $"{x.Nombre} ({x.Cliente})" });

        var servicios = (respuestaServicios.Datos ?? new List<Servicio>())
            .Where(x => x.Activo)
            .Select(x => new { x.Id, Texto = $"{x.Nombre} - ₡{x.Precio:N2}" });

        ViewBag.Mascotas = new SelectList(mascotas, "Id", "Texto");
        ViewBag.Veterinarios = new SelectList(respuestaVeterinarios.Datos ?? new List<Usuario>(), "Id", "NombreCompleto");
        ViewBag.Servicios = new SelectList(servicios, "Id", "Texto");
    }

    private void MostrarMensaje(bool fueExitoso, string texto)
    {
        TempData["Mensaje"] = texto;
        TempData["TipoMensaje"] = fueExitoso ? "success" : "danger";
    }
}
