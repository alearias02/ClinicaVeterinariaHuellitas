using Microsoft.AspNetCore.Mvc;
using Veterinaria.Abstracciones.Interfaces.API;
using Veterinaria.Abstracciones.Interfaces.Flujo;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.API.Controllers
{
    [Route("api/[controller]")]
    public class UsuariosController : ApiBaseController, IUsuariosController
    {
        private readonly IUsuarioFlujo _usuarioFlujo;

        public UsuariosController(IUsuarioFlujo usuarioFlujo)
        {
            _usuarioFlujo = usuarioFlujo;
        }

        // POST: api/Usuarios/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest login)
        {
            var resultado = await _usuarioFlujo.Login(login);
            return Responder(resultado);
        }

        // GET: api/Usuarios
        [HttpGet]
        public async Task<IActionResult> Obtener()
        {
            var usuarios = await _usuarioFlujo.Obtener();
            return Ok(usuarios);
        }

        // GET: api/Usuarios/5
        [HttpGet("{Id:guid}")]
        public async Task<IActionResult> Obtener([FromRoute] Guid Id)
        {
            var resultado = await _usuarioFlujo.Obtener(Id);
            return Responder(resultado);
        }

        // POST: api/Usuarios
        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] UsuarioRequest usuario)
        {
            var resultado = await _usuarioFlujo.Agregar(usuario);
            if (!resultado.Exito)
                return Error(resultado);

            return CreatedAtAction(nameof(Obtener), new { Id = resultado.Datos!.Id }, resultado.Datos);
        }

        // PUT: api/Usuarios/5
        [HttpPut("{Id:guid}")]
        public async Task<IActionResult> Editar([FromRoute] Guid Id, [FromBody] UsuarioActualizarRequest usuario)
        {
            var resultado = await _usuarioFlujo.Editar(Id, usuario);
            return Responder(resultado);
        }

        // GET: api/Usuarios/veterinarios
        [HttpGet("veterinarios")]
        public async Task<IActionResult> Veterinarios()
        {
            var veterinarios = await _usuarioFlujo.ObtenerVeterinarios();
            return Ok(veterinarios);
        }
    }
}
