using Microsoft.EntityFrameworkCore;
using Veterinaria.Abstracciones.Entidades;
using Veterinaria.Abstracciones.Interfaces.DA;
using Veterinaria.DA.Contexto;

namespace Veterinaria.DA.Repositorios
{
    public class ServicioDA : IServicioDA
    {
        private readonly VeterinariaContext _veterinariaContext;

        public ServicioDA(VeterinariaContext veterinariaContext)
        {
            _veterinariaContext = veterinariaContext;
        }

        public async Task<List<Servicio>> Obtener()
        {
            return await _veterinariaContext.Servicios.OrderBy(x => x.Nombre).ToListAsync();
        }

        public async Task<Servicio?> Obtener(int Id)
        {
            return await _veterinariaContext.Servicios.FindAsync(Id);
        }

        public async Task<bool> ExisteNombre(string nombre, int? idExcluido = null)
        {
            return await _veterinariaContext.Servicios.AnyAsync(x => x.Nombre == nombre && x.Id != idExcluido);
        }

        public async Task<int> ContarCitas(int idServicio)
        {
            return await _veterinariaContext.Citas.CountAsync(x => x.ServicioId == idServicio);
        }

        public async Task Agregar(Servicio servicio)
        {
            _veterinariaContext.Servicios.Add(servicio);
            await _veterinariaContext.SaveChangesAsync();
        }

        public async Task Guardar()
        {
            await _veterinariaContext.SaveChangesAsync();
        }

        public async Task Eliminar(Servicio servicio)
        {
            _veterinariaContext.Servicios.Remove(servicio);
            await _veterinariaContext.SaveChangesAsync();
        }
    }
}
