using Microsoft.AspNetCore.Mvc;
using Veterinaria.Abstracciones.Interfaces.API;
using Veterinaria.Abstracciones.Interfaces.Flujo;

namespace Veterinaria.API.Controllers
{
    [Route("api/[controller]")]
    public class EspecieController : ApiBaseController, IEspecieController
    {
        private readonly IMascotaFlujo _mascotaFlujo;

        public EspecieController(IMascotaFlujo mascotaFlujo)
        {
            _mascotaFlujo = mascotaFlujo;
        }

        // GET api/Especie
        [HttpGet]
        public async Task<IActionResult> Obtener()
        {
            return Ok(await _mascotaFlujo.ObtenerEspecies());
        }
    }
}
