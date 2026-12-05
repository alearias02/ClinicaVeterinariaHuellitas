using Microsoft.EntityFrameworkCore;
using Veterinaria.Abstracciones.Entidades;
using Veterinaria.Abstracciones.Interfaces.DA;
using Veterinaria.Abstracciones.Modelos;
using Veterinaria.DA.Contexto;

namespace Veterinaria.DA.Repositorios
{
    public class ServicioDA : IServicioDA
    {
        private readonly VeterinariaContext _contexto;

        public ServicioDA(VeterinariaContext contexto)
        {
            _contexto = contexto;
        }

        public async Task<List<Servicio>> Obtener(ServicioFiltro filtro)
        {
            var consulta = _contexto.Servicios.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtro.Buscar))
                consulta = consulta.Where(s => s.Nombre.Contains(filtro.Buscar));

            consulta = filtro.Orden == "precio"
                ? consulta.OrderBy(s => s.Precio)
                : consulta.OrderBy(s => s.Nombre);

            return await consulta.ToListAsync();
        }

        public async Task<Servicio?> Obtener(int Id)
        {
            return await _contexto.Servicios.FindAsync(Id);
        }

        public async Task<bool> ExisteNombre(string nombre, int? idExcluido = null)
        {
            return await _contexto.Servicios.AnyAsync(s => s.Nombre == nombre && s.Id != idExcluido);
        }

        public async Task<int> ContarCitas(int idServicio)
        {
            return await _contexto.Citas.CountAsync(s => s.ServicioId == idServicio);
        }

        public async Task Agregar(Servicio servicio)
        {
            _contexto.Servicios.Add(servicio);
            await _contexto.SaveChangesAsync();
        }

        public async Task Guardar()
        {
            await _contexto.SaveChangesAsync();
        }

        public async Task Eliminar(Servicio servicio)
        {
            _contexto.Servicios.Remove(servicio);
            await _contexto.SaveChangesAsync();
        }
    }
}
