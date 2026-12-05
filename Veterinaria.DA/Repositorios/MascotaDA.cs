using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Veterinaria.Abstracciones.Entidades;
using Veterinaria.Abstracciones.Interfaces.DA;
using Veterinaria.Abstracciones.Modelos;
using Veterinaria.DA.Contexto;

namespace Veterinaria.DA.Repositorios
{
    public class MascotaDA : IMascotaDA
    {
        private readonly VeterinariaContext _contexto;

        public MascotaDA(VeterinariaContext contexto)
        {
            _contexto = contexto;
        }

        public async Task<List<Mascota>> Obtener(Guid? clienteId)
        {
            var consulta = _contexto.Mascotas.Include(m => m.Cliente).Include(m => m.Especie).AsQueryable();

            if (clienteId.HasValue)
                consulta = consulta.Where(m => m.ClienteId == clienteId.Value);

            return await consulta.OrderBy(m => m.Nombre).ToListAsync();
        }

        public async Task<Mascota?> Obtener(Guid Id)
        {
            return await _contexto.Mascotas.Include(m => m.Cliente).Include(m => m.Especie).FirstOrDefaultAsync(m => m.Id == Id);
        }

        public async Task<int> ContarCitas(Guid idMascota)
        {
            return await _contexto.Citas.CountAsync(m => m.MascotaId == idMascota);
        }

        public async Task<List<Especie>> ObtenerEspecies()
        {
            return await _contexto.Especies.OrderBy(m => m.Id).ToListAsync();
        }

        public async Task<Especie?> ObtenerEspecie(int Id)
        {
            return await _contexto.Especies.FindAsync(Id);
        }

        public async Task<List<HistorialResponse>> Historial(Guid idMascota)
        {
            var parametroMascota = new SqlParameter("@MascotaId", idMascota);

            return await _contexto.Database
                .SqlQueryRaw<HistorialResponse>("EXEC dbo.sp_HistorialMascota @MascotaId", parametroMascota)
                .ToListAsync();
        }

        public async Task Agregar(Mascota mascota)
        {
            _contexto.Mascotas.Add(mascota);
            await _contexto.SaveChangesAsync();
        }

        public async Task Guardar()
        {
            await _contexto.SaveChangesAsync();
        }

        public async Task Eliminar(Mascota mascota)
        {
            _contexto.Mascotas.Remove(mascota);
            await _contexto.SaveChangesAsync();
        }
    }
}
