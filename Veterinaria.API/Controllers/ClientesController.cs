using Microsoft.AspNetCore.Mvc;
using Veterinaria.Abstracciones.Interfaces.API;
using Veterinaria.Abstracciones.Interfaces.Flujo;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.API.Controllers
{
    [Route("api/[controller]")]
    public class ClientesController : ApiBaseController, IClientesController
    {
        private readonly IClienteFlujo _clienteFlujo;

        public ClientesController(IClienteFlujo clienteFlujo)
        {
            _clienteFlujo = clienteFlujo;
        }

        // GET: api/Clientes
        [HttpGet]
        public async Task<IActionResult> Obtener([FromQuery] string? buscar)
        {
            var clientes = await _clienteFlujo.Obtener(buscar);
            return Ok(clientes);
        }

        // GET: api/Clientes/5
        [HttpGet("{Id:guid}")]
        public async Task<IActionResult> Obtener([FromRoute] Guid Id)
        {
            var resultado = await _clienteFlujo.Obtener(Id);
            return Responder(resultado);
        }

        // POST: api/Clientes
        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] ClienteRequest cliente)
        {
            var resultado = await _clienteFlujo.Agregar(cliente);
            if (!resultado.Exito)
                return Error(resultado);

            return CreatedAtAction(nameof(Obtener), new { Id = resultado.Datos!.Id }, resultado.Datos);
        }

        // PUT: api/Clientes/5
        [HttpPut("{Id:guid}")]
        public async Task<IActionResult> Editar([FromRoute] Guid Id, [FromBody] ClienteActualizarRequest cliente)
        {
            var resultado = await _clienteFlujo.Editar(Id, cliente);
            return Responder(resultado);
        }

        // DELETE: api/Clientes/5
        [HttpDelete("{Id:guid}")]
        public async Task<IActionResult> Eliminar([FromRoute] Guid Id)
        {
            var resultado = await _clienteFlujo.Eliminar(Id);
            return Responder(resultado);
        }

        // GET: api/Clientes/5/mascotas
        [HttpGet("{Id:guid}/mascotas")]
        public async Task<IActionResult> Mascotas([FromRoute] Guid Id)
        {
            var resultado = await _clienteFlujo.Mascotas(Id);
            return Responder(resultado);
        }
    }
}
