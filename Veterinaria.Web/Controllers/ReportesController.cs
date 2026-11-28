using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Veterinaria.Web.Models;
using Veterinaria.Web.ServiceGateway;

namespace Veterinaria.Web.Controllers;

[Authorize(Roles = "Administrador")]
public class ReportesController : Controller
{
    private readonly ICitaApi _citaApi;

    public ReportesController(ICitaApi citaApi)
    {
        _citaApi = citaApi;
    }

    // GET: Reportes/Ingresos?desde=2026-11-01&hasta=2026-11-30
    public async Task<IActionResult> Ingresos(DateTime? desde, DateTime? hasta)
    {
        var fechaDesde = desde ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var fechaHasta = hasta ?? DateTime.Today;

        var respuesta = await _citaApi.ObtenerIngresosAsync(fechaDesde, fechaHasta);
        if (!respuesta.Exito)
            MostrarMensaje(false, respuesta.Mensaje);

        ViewBag.Desde = fechaDesde;
        ViewBag.Hasta = fechaHasta;
        return View(respuesta.Datos ?? new List<IngresoServicio>());
    }

    private void MostrarMensaje(bool fueExitoso, string texto)
    {
        TempData["Mensaje"] = texto;
        TempData["TipoMensaje"] = fueExitoso ? "success" : "danger";
    }
}
