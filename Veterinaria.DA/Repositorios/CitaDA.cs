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
        private readonly VeterinariaContext _contexto;

        public CitaDA(VeterinariaContext contexto)
        {
            _contexto = contexto;
        }

        public async Task<List<Cita>> Obtener(CitaFiltro filtro)
        {
            var consulta = _contexto.Citas
                .Include(c => c.Mascota).ThenInclude(m => m!.Cliente)
                .Include(c => c.Veterinario)
                .Include(c => c.Servicio)
                .AsQueryable();

            if (filtro.Fecha.HasValue)
                consulta = consulta.Where(c => c.FechaHora >= filtro.Fecha.Value.Date && c.FechaHora < filtro.Fecha.Value.Date.AddDays(1));

            if (filtro.Estado.HasValue)
                consulta = consulta.Where(c => c.Estado == filtro.Estado.Value);

            return await consulta.OrderByDescending(c => c.FechaHora).ToListAsync();
        }

        public async Task<Cita?> Obtener(Guid Id)
        {
            return await _contexto.Citas
                .Include(c => c.Mascota).ThenInclude(m => m!.Cliente)
                .Include(c => c.Veterinario)
                .Include(c => c.Servicio)
                .FirstOrDefaultAsync(c => c.Id == Id);
        }

        public async Task<bool> VeterinarioOcupado(Guid idVeterinario, DateTime fechaHora, Guid? idExcluido = null)
        {
            return await _contexto.Citas.AnyAsync(c => c.VeterinarioId == idVeterinario
                && c.FechaHora == fechaHora
                && c.Estado == EstadoCita.Programada
                && c.Id != idExcluido);
        }

        public async Task<List<AgendaResponse>> AgendaDelDia(DateTime fecha)
        {
            var parametroFecha = new SqlParameter("@Fecha", fecha.Date);

            return await _contexto.Database
                .SqlQueryRaw<AgendaResponse>("EXEC dbo.sp_AgendaDelDia @Fecha", parametroFecha)
                .ToListAsync();
        }

        public async Task<List<IngresoServicioResponse>> IngresosPorServicio(DateTime desde, DateTime hasta)
        {
            var parametroDesde = new SqlParameter("@Desde", desde.Date);
            var parametroHasta = new SqlParameter("@Hasta", hasta.Date);

            return await _contexto.Database
                .SqlQueryRaw<IngresoServicioResponse>("EXEC dbo.sp_IngresosPorServicio @Desde, @Hasta", parametroDesde, parametroHasta)
                .ToListAsync();
        }

        public async Task Agregar(Cita cita)
        {
            _contexto.Citas.Add(cita);
            await _contexto.SaveChangesAsync();
        }

        public async Task Guardar()
        {
            await _contexto.SaveChangesAsync();
        }
    }
}
