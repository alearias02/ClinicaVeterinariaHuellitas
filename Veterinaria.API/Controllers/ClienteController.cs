using Microsoft.AspNetCore.Mvc;
using Veterinaria.Abstracciones.Interfaces.API;
using Veterinaria.Abstracciones.Interfaces.Flujo;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.API.Controllers
{
    [Route("api/[controller]")]
    public class ClienteController : ApiBaseController, IClienteController
    {
        private readonly IClienteFlujo _clienteFlujo;

        public ClienteController(IClienteFlujo clienteFlujo)
        {
            _clienteFlujo = clienteFlujo;
        }

        // GET api/Cliente
        [HttpGet]
        public async Task<IActionResult> Obtener([FromQuery] string? buscar)
        {
            return Ok(await _clienteFlujo.Obtener(buscar));
        }

        // GET api/Cliente/{Id}
        [HttpGet("{Id:guid}")]
        public async Task<IActionResult> Obtener([FromRoute] Guid Id)
        {
            return Responder(await _clienteFlujo.Obtener(Id));
        }

        // POST api/Cliente
        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] ClienteRequest cliente)
        {
            var resultado = await _clienteFlujo.Agregar(cliente);
            if (!resultado.Exito)
                return Error(resultado);

            return CreatedAtAction(nameof(Obtener), new { Id = resultado.Datos!.Id }, resultado.Datos);
        }

        // PUT api/Cliente/{Id}
        [HttpPut("{Id:guid}")]
        public async Task<IActionResult> Editar([FromRoute] Guid Id, [FromBody] ClienteActualizarRequest cliente)
        {
            return Responder(await _clienteFlujo.Editar(Id, cliente));
        }

        // DELETE api/Cliente/{Id}
        [HttpDelete("{Id:guid}")]
        public async Task<IActionResult> Eliminar([FromRoute] Guid Id)
        {
            return Responder(await _clienteFlujo.Eliminar(Id));
        }

        // GET api/Cliente/{Id}/mascotas
        [HttpGet("{Id:guid}/mascotas")]
        public async Task<IActionResult> Mascotas([FromRoute] Guid Id)
        {
            return Responder(await _clienteFlujo.Mascotas(Id));
        }
    }
}
