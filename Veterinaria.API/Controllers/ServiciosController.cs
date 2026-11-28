using Microsoft.AspNetCore.Mvc;
using Veterinaria.Abstracciones.Interfaces.API;
using Veterinaria.Abstracciones.Interfaces.Flujo;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.API.Controllers
{
    [Route("api/[controller]")]
    public class ServiciosController : ApiBaseController, IServiciosController
    {
        private readonly IServicioFlujo _servicioFlujo;

        public ServiciosController(IServicioFlujo servicioFlujo)
        {
            _servicioFlujo = servicioFlujo;
        }

        // GET: api/Servicios
        [HttpGet]
        public async Task<IActionResult> Obtener()
        {
            var servicios = await _servicioFlujo.Obtener();
            return Ok(servicios);
        }

        // GET: api/Servicios/5
        [HttpGet("{Id:int}")]
        public async Task<IActionResult> Obtener([FromRoute] int Id)
        {
            var resultado = await _servicioFlujo.Obtener(Id);
            return Responder(resultado);
        }

        // POST: api/Servicios
        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] ServicioRequest servicio)
        {
            var resultado = await _servicioFlujo.Agregar(servicio);
            if (!resultado.Exito)
                return Error(resultado);

            return CreatedAtAction(nameof(Obtener), new { Id = resultado.Datos!.Id }, resultado.Datos);
        }

        // PUT: api/Servicios/5
        [HttpPut("{Id:int}")]
        public async Task<IActionResult> Editar([FromRoute] int Id, [FromBody] ServicioActualizarRequest servicio)
        {
            var resultado = await _servicioFlujo.Editar(Id, servicio);
            return Responder(resultado);
        }

        // DELETE: api/Servicios/5
        [HttpDelete("{Id:int}")]
        public async Task<IActionResult> Eliminar([FromRoute] int Id)
        {
            var resultado = await _servicioFlujo.Eliminar(Id);
            return Responder(resultado);
        }
    }
}
