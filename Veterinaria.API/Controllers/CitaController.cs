using Microsoft.AspNetCore.Mvc;
using Veterinaria.Abstracciones.Excepciones;
using Veterinaria.Abstracciones.Interfaces.API;
using Veterinaria.Abstracciones.Interfaces.Flujo;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.API.Controllers
{
    [Route("api/[controller]")]
    public class CitaController : ApiBaseController, ICitaController
    {
        private readonly ICitaFlujo _citaFlujo;

        public CitaController(ICitaFlujo citaFlujo)
        {
            _citaFlujo = citaFlujo;
        }

        // GET api/Cita
        [HttpGet]
        public async Task<IActionResult> Obtener([FromQuery] CitaFiltro filtro)
        {
            return Ok(await _citaFlujo.Obtener(filtro));
        }

        // GET api/Cita/{Id}
        [HttpGet("{Id:guid}")]
        public async Task<IActionResult> Obtener([FromRoute] Guid Id)
        {
            return Responder(await _citaFlujo.Obtener(Id));
        }

        // POST api/Cita
        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] CitaRequest cita)
        {
            try
            {
                var resultado = await _citaFlujo.Agregar(cita);
                if (!resultado.Exito)
                    return Error(resultado);

                return CreatedAtAction(nameof(Obtener), new { Id = resultado.Datos!.Id }, resultado.Datos);
            }
            catch (FechaInvalidaException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // PUT api/Cita/{Id}
        [HttpPut("{Id:guid}")]
        public async Task<IActionResult> Editar([FromRoute] Guid Id, [FromBody] CitaRequest cita)
        {
            return Responder(await _citaFlujo.Editar(Id, cita));
        }

        // PUT api/Cita/{Id}/atender
        [HttpPut("{Id:guid}/atender")]
        public async Task<IActionResult> Atender([FromRoute] Guid Id, [FromBody] AtenderRequest atender)
        {
            return Responder(await _citaFlujo.Atender(Id, atender));
        }

        // PUT api/Cita/{Id}/cancelar
        [HttpPut("{Id:guid}/cancelar")]
        public async Task<IActionResult> Cancelar([FromRoute] Guid Id)
        {
            return Responder(await _citaFlujo.Cancelar(Id));
        }

        // GET api/Cita/agenda
        [HttpGet("agenda")]
        public async Task<IActionResult> Agenda([FromQuery] DateTime? fecha)
        {
            return Ok(await _citaFlujo.Agenda(fecha));
        }

        // GET api/Cita/ingresos
        [HttpGet("ingresos")]
        public async Task<IActionResult> Ingresos([FromQuery] DateTime? desde, [FromQuery] DateTime? hasta)
        {
            return Responder(await _citaFlujo.Ingresos(desde, hasta));
        }
    }
}
