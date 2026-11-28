using Microsoft.AspNetCore.Mvc;
using Veterinaria.Abstracciones.Interfaces.API;
using Veterinaria.Abstracciones.Interfaces.Flujo;

namespace Veterinaria.API.Controllers
{
    [Route("api/[controller]")]
    public class EspeciesController : ApiBaseController, IEspeciesController
    {
        private readonly IMascotaFlujo _mascotaFlujo;

        public EspeciesController(IMascotaFlujo mascotaFlujo)
        {
            _mascotaFlujo = mascotaFlujo;
        }

        // GET: api/Especies
        [HttpGet]
        public async Task<IActionResult> Obtener()
        {
            var especies = await _mascotaFlujo.ObtenerEspecies();
            return Ok(especies);
        }
    }
}
