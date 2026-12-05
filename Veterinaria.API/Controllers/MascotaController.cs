using Microsoft.AspNetCore.Mvc;
using Veterinaria.Abstracciones.Interfaces.API;
using Veterinaria.Abstracciones.Interfaces.Flujo;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.API.Controllers
{
    [Route("api/[controller]")]
    public class MascotaController : ApiBaseController, IMascotaController
    {
        private readonly IMascotaFlujo _mascotaFlujo;

        public MascotaController(IMascotaFlujo mascotaFlujo)
        {
            _mascotaFlujo = mascotaFlujo;
        }

        // GET api/Mascota
        [HttpGet]
        public async Task<IActionResult> Obtener([FromQuery] Guid? clienteId)
        {
            return Ok(await _mascotaFlujo.Obtener(clienteId));
        }

        // GET api/Mascota/{Id}
        [HttpGet("{Id:guid}")]
        public async Task<IActionResult> Obtener([FromRoute] Guid Id)
        {
            return Responder(await _mascotaFlujo.Obtener(Id));
        }

        // POST api/Mascota
        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] MascotaRequest mascota)
        {
            var resultado = await _mascotaFlujo.Agregar(mascota);
            if (!resultado.Exito)
                return Error(resultado);

            return CreatedAtAction(nameof(Obtener), new { Id = resultado.Datos!.Id }, resultado.Datos);
        }

        // PUT api/Mascota/{Id}
        [HttpPut("{Id:guid}")]
        public async Task<IActionResult> Editar([FromRoute] Guid Id, [FromBody] MascotaActualizarRequest mascota)
        {
            return Responder(await _mascotaFlujo.Editar(Id, mascota));
        }

        // DELETE api/Mascota/{Id}
        [HttpDelete("{Id:guid}")]
        public async Task<IActionResult> Eliminar([FromRoute] Guid Id)
        {
            return Responder(await _mascotaFlujo.Eliminar(Id));
        }

        // GET api/Mascota/{Id}/historial
        [HttpGet("{Id:guid}/historial")]
        public async Task<IActionResult> Historial([FromRoute] Guid Id)
        {
            return Responder(await _mascotaFlujo.Historial(Id));
        }
    }
}
