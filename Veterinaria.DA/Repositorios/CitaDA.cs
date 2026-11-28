using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Veterinaria.Abstracciones.Entidades;
using Veterinaria.Abstracciones.Interfaces.DA;
using Veterinaria.Abstracciones.Modelos;
using Veterinaria.DA.Contexto;

namespace Veterinaria.DA.Repositorios
{
    public class CitaDA : ICitaDA
    {
        private readonly VeterinariaContext _veterinariaContext;

        public CitaDA(VeterinariaContext veterinariaContext)
        {
            _veterinariaContext = veterinariaContext;
        }

        public async Task<List<Cita>> Obtener(CitaFiltro filtros)
        {
            var citas = _veterinariaContext.Citas
                .Include(x => x.Mascota).ThenInclude(x => x!.Cliente)
                .Include(x => x.Veterinario)
                .Include(x => x.Servicio)
                .AsQueryable();

            if (filtros.Fecha.HasValue)
                citas = citas.Where(x => x.FechaHora >= filtros.Fecha.Value.Date && x.FechaHora < filtros.Fecha.Value.Date.AddDays(1));

            if (filtros.Estado.HasValue)
                citas = citas.Where(x => x.Estado == filtros.Estado.Value);

            return await citas.OrderByDescending(x => x.FechaHora).ToListAsync();
        }

        public async Task<Cita?> Obtener(Guid Id)
        {
            return await _veterinariaContext.Citas
                .Include(x => x.Mascota).ThenInclude(x => x!.Cliente)
                .Include(x => x.Veterinario)
                .Include(x => x.Servicio)
                .FirstOrDefaultAsync(x => x.Id == Id);
        }

        public async Task<bool> VeterinarioOcupado(Guid idVeterinario, DateTime fechaHora, Guid? idExcluido = null)
        {
            return await _veterinariaContext.Citas.AnyAsync(x => x.VeterinarioId == idVeterinario
                && x.FechaHora == fechaHora
                && x.Estado == EstadoCita.Programada
                && x.Id != idExcluido);
        }

        public async Task<List<AgendaResponse>> AgendaDelDia(DateTime fecha)
        {
            var parametroFecha = new SqlParameter("@Fecha", fecha.Date);

            return await _veterinariaContext.Database
                .SqlQueryRaw<AgendaResponse>("EXEC dbo.sp_AgendaDelDia @Fecha", parametroFecha)
                .ToListAsync();
        }

        public async Task<List<IngresoServicioResponse>> IngresosPorServicio(DateTime desde, DateTime hasta)
        {
            var parametroDesde = new SqlParameter("@Desde", desde.Date);
            var parametroHasta = new SqlParameter("@Hasta", hasta.Date);

            return await _veterinariaContext.Database
                .SqlQueryRaw<IngresoServicioResponse>("EXEC dbo.sp_IngresosPorServicio @Desde, @Hasta", parametroDesde, parametroHasta)
                .ToListAsync();
        }

        public async Task Agregar(Cita cita)
        {
            _veterinariaContext.Citas.Add(cita);
            await _veterinariaContext.SaveChangesAsync();
        }

        public async Task Guardar()
        {
            await _veterinariaContext.SaveChangesAsync();
        }
    }
}
