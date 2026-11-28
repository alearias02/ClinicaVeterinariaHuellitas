using Microsoft.AspNetCore.Mvc;
using Veterinaria.Abstracciones.Interfaces.API;
using Veterinaria.Abstracciones.Interfaces.Flujo;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.API.Controllers
{
    [Route("api/[controller]")]
    public class MascotasController : ApiBaseController, IMascotasController
    {
        private readonly IMascotaFlujo _mascotaFlujo;

        public MascotasController(IMascotaFlujo mascotaFlujo)
        {
            _mascotaFlujo = mascotaFlujo;
        }

        // GET: api/Mascotas
        [HttpGet]
        public async Task<IActionResult> Obtener([FromQuery] Guid? clienteId)
        {
            var mascotas = await _mascotaFlujo.Obtener(clienteId);
            return Ok(mascotas);
        }

        // GET: api/Mascotas/5
        [HttpGet("{Id:guid}")]
        public async Task<IActionResult> Obtener([FromRoute] Guid Id)
        {
            var resultado = await _mascotaFlujo.Obtener(Id);
            return Responder(resultado);
        }

        // POST: api/Mascotas
        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] MascotaRequest mascota)
        {
            var resultado = await _mascotaFlujo.Agregar(mascota);
            if (!resultado.Exito)
                return Error(resultado);

            return CreatedAtAction(nameof(Obtener), new { Id = resultado.Datos!.Id }, resultado.Datos);
        }

        // PUT: api/Mascotas/5
        [HttpPut("{Id:guid}")]
        public async Task<IActionResult> Editar([FromRoute] Guid Id, [FromBody] MascotaActualizarRequest mascota)
        {
            var resultado = await _mascotaFlujo.Editar(Id, mascota);
            return Responder(resultado);
        }

        // DELETE: api/Mascotas/5
        [HttpDelete("{Id:guid}")]
        public async Task<IActionResult> Eliminar([FromRoute] Guid Id)
        {
            var resultado = await _mascotaFlujo.Eliminar(Id);
            return Responder(resultado);
        }

        // GET: api/Mascotas/5/historial
        [HttpGet("{Id:guid}/historial")]
        public async Task<IActionResult> Historial([FromRoute] Guid Id)
        {
            var resultado = await _mascotaFlujo.Historial(Id);
            return Responder(resultado);
        }
    }
}
