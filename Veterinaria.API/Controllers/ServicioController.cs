using Microsoft.AspNetCore.Mvc;
using Veterinaria.Abstracciones.Interfaces.API;
using Veterinaria.Abstracciones.Interfaces.Flujo;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.API.Controllers
{
    [Route("api/[controller]")]
    public class ServicioController : ApiBaseController, IServicioController
    {
        private readonly IServicioFlujo _servicioFlujo;

        public ServicioController(IServicioFlujo servicioFlujo)
        {
            _servicioFlujo = servicioFlujo;
        }

        // GET api/Servicio?buscar=vacuna&orden=precio
        [HttpGet]
        public async Task<IActionResult> Obtener([FromQuery] ServicioFiltro filtro)
        {
            return Ok(await _servicioFlujo.Obtener(filtro));
        }

        // GET api/Servicio/{Id}
        [HttpGet("{Id:int}")]
        public async Task<IActionResult> Obtener([FromRoute] int Id)
        {
            return Responder(await _servicioFlujo.Obtener(Id));
        }

        // POST api/Servicio
        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] ServicioRequest servicio)
        {
            var resultado = await _servicioFlujo.Agregar(servicio);
            if (!resultado.Exito)
                return Error(resultado);

            return CreatedAtAction(nameof(Obtener), new { Id = resultado.Datos!.Id }, resultado.Datos);
        }

        // PUT api/Servicio/{Id}
        [HttpPut("{Id:int}")]
        public async Task<IActionResult> Editar([FromRoute] int Id, [FromBody] ServicioActualizarRequest servicio)
        {
            return Responder(await _servicioFlujo.Editar(Id, servicio));
        }

        // DELETE api/Servicio/{Id}
        [HttpDelete("{Id:int}")]
        public async Task<IActionResult> Eliminar([FromRoute] int Id)
        {
            return Responder(await _servicioFlujo.Eliminar(Id));
        }
    }
}
