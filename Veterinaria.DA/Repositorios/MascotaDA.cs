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
        private readonly VeterinariaContext _veterinariaContext;

        public MascotaDA(VeterinariaContext veterinariaContext)
        {
            _veterinariaContext = veterinariaContext;
        }

        public async Task<List<Mascota>> Obtener(Guid? clienteId)
        {
            var mascotas = _veterinariaContext.Mascotas.Include(x => x.Cliente).Include(x => x.Especie).AsQueryable();

            if (clienteId.HasValue)
                mascotas = mascotas.Where(x => x.ClienteId == clienteId.Value);

            return await mascotas.OrderBy(x => x.Nombre).ToListAsync();
        }

        public async Task<Mascota?> Obtener(Guid Id)
        {
            return await _veterinariaContext.Mascotas.Include(x => x.Cliente).Include(x => x.Especie).FirstOrDefaultAsync(x => x.Id == Id);
        }

        public async Task<int> ContarCitas(Guid idMascota)
        {
            return await _veterinariaContext.Citas.CountAsync(x => x.MascotaId == idMascota);
        }

        public async Task<List<Especie>> ObtenerEspecies()
        {
            return await _veterinariaContext.Especies.OrderBy(x => x.Id).ToListAsync();
        }

        public async Task<Especie?> ObtenerEspecie(int Id)
        {
            return await _veterinariaContext.Especies.FindAsync(Id);
        }

        public async Task<List<HistorialResponse>> Historial(Guid idMascota)
        {
            var parametroMascota = new SqlParameter("@MascotaId", idMascota);

            return await _veterinariaContext.Database
                .SqlQueryRaw<HistorialResponse>("EXEC dbo.sp_HistorialMascota @MascotaId", parametroMascota)
                .ToListAsync();
        }

        public async Task Agregar(Mascota mascota)
        {
            _veterinariaContext.Mascotas.Add(mascota);
            await _veterinariaContext.SaveChangesAsync();
        }

        public async Task Guardar()
        {
            await _veterinariaContext.SaveChangesAsync();
        }

        public async Task Eliminar(Mascota mascota)
        {
            _veterinariaContext.Mascotas.Remove(mascota);
            await _veterinariaContext.SaveChangesAsync();
        }
    }
}
