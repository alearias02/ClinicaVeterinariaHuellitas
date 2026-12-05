using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Veterinaria.Abstracciones.Modelos;
using Veterinaria.Web.ServiceGateway;

namespace Veterinaria.Web.Controllers;

[Authorize(Roles = "Administrador")]
public class ReportesController : Controller
{
    private readonly ICitaApiServicio _citas;

    public ReportesController(ICitaApiServicio citas)
    {
        _citas = citas;
    }

    // GET /Reportes/Ingresos?desde=2026-11-01&hasta=2026-11-30
    public async Task<IActionResult> Ingresos(DateTime? desde, DateTime? hasta)
    {
        var inicio = desde ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var fin = hasta ?? DateTime.Today;
        ViewData["Title"] = "Ingresos por servicio";

        var ingresos = new List<IngresoServicioResponse>();
        if (inicio > fin)
            ModelState.AddModelError(string.Empty, "La fecha desde no puede ser mayor a la fecha hasta");
        else
            ingresos = await _citas.IngresosAsync(inicio, fin);

        return View(new { Desde = inicio, Hasta = fin, Servicios = ingresos, Total = ingresos.Sum(i => i.Total) });
    }
}
