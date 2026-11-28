using Microsoft.AspNetCore.Mvc;
using Veterinaria.Abstracciones.Interfaces.API;
using Veterinaria.Abstracciones.Interfaces.Flujo;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.API.Controllers
{
    [Route("api/[controller]")]
    public class CitasController : ApiBaseController, ICitasController
    {
        private readonly ICitaFlujo _citaFlujo;

        public CitasController(ICitaFlujo citaFlujo)
        {
            _citaFlujo = citaFlujo;
        }

        // GET: api/Citas
        [HttpGet]
        public async Task<IActionResult> Obtener([FromQuery] CitaFiltro filtros)
        {
            var citas = await _citaFlujo.Obtener(filtros);
            return Ok(citas);
        }

        // GET: api/Citas/5
        [HttpGet("{Id:guid}")]
        public async Task<IActionResult> Obtener([FromRoute] Guid Id)
        {
            var resultado = await _citaFlujo.Obtener(Id);
            return Responder(resultado);
        }

        // POST: api/Citas
        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] CitaRequest cita)
        {
            var resultado = await _citaFlujo.Agregar(cita);
            if (!resultado.Exito)
                return Error(resultado);

            return CreatedAtAction(nameof(Obtener), new { Id = resultado.Datos!.Id }, resultado.Datos);
        }

        // PUT: api/Citas/5
        [HttpPut("{Id:guid}")]
        public async Task<IActionResult> Editar([FromRoute] Guid Id, [FromBody] CitaRequest cita)
        {
            var resultado = await _citaFlujo.Editar(Id, cita);
            return Responder(resultado);
        }

        // PUT: api/Citas/5/atender
        [HttpPut("{Id:guid}/atender")]
        public async Task<IActionResult> Atender([FromRoute] Guid Id, [FromBody] AtenderRequest atender)
        {
            var resultado = await _citaFlujo.Atender(Id, atender);
            return Responder(resultado);
        }

        // PUT: api/Citas/5/cancelar
        [HttpPut("{Id:guid}/cancelar")]
        public async Task<IActionResult> Cancelar([FromRoute] Guid Id)
        {
            var resultado = await _citaFlujo.Cancelar(Id);
            return Responder(resultado);
        }

        // GET: api/Citas/agenda
        [HttpGet("agenda")]
        public async Task<IActionResult> Agenda([FromQuery] DateTime? fecha)
        {
            var agenda = await _citaFlujo.Agenda(fecha);
            return Ok(agenda);
        }

        // GET: api/Citas/ingresos
        [HttpGet("ingresos")]
        public async Task<IActionResult> Ingresos([FromQuery] DateTime? desde, [FromQuery] DateTime? hasta)
        {
            var resultado = await _citaFlujo.Ingresos(desde, hasta);
            return Responder(resultado);
        }
    }
}
