using Veterinaria.Abstracciones.Entidades;
using Veterinaria.Abstracciones.Interfaces.DA;
using Veterinaria.Abstracciones.Interfaces.Flujo;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.Flujo.Flujos
{
    public class CitaFlujo : ICitaFlujo
    {
        private readonly ICitaDA _citaDA;
        private readonly IMascotaDA _mascotaDA;
        private readonly IUsuarioDA _usuarioDA;
        private readonly IServicioDA _servicioDA;

        public CitaFlujo(ICitaDA citaDA, IMascotaDA mascotaDA, IUsuarioDA usuarioDA, IServicioDA servicioDA)
        {
            _citaDA = citaDA;
            _mascotaDA = mascotaDA;
            _usuarioDA = usuarioDA;
            _servicioDA = servicioDA;
        }

        public async Task<List<CitaResponse>> Obtener(CitaFiltro filtros)
        {
            var citas = await _citaDA.Obtener(filtros);
            return citas.Select(Mapeo.Cita).ToList();
        }

        public async Task<Resultado<CitaResponse>> Obtener(Guid Id)
        {
            var cita = await _citaDA.Obtener(Id);
            if (cita == null)
                return Resultado<CitaResponse>.Fallido(TipoError.NoEncontrado, $"No existe la cita {Id}");

            return Resultado<CitaResponse>.Exitoso(Mapeo.Cita(cita));
        }

        public async Task<Resultado<CitaResponse>> Agregar(CitaRequest citaRequest)
        {
            if (citaRequest.FechaHora <= DateTime.Now)
                return Resultado<CitaResponse>.Fallido(TipoError.Validacion, "La fecha y hora de la cita debe ser futura");

            var errorValidacion = await Validar(citaRequest, idExcluido: null);
            if (errorValidacion != null)
                return Resultado<CitaResponse>.Fallido(errorValidacion.Error, errorValidacion.Mensaje);

            var servicio = await _servicioDA.Obtener(citaRequest.ServicioId);
            var nuevaCita = new Cita
            {
                Id = Guid.NewGuid(),
                MascotaId = citaRequest.MascotaId,
                VeterinarioId = citaRequest.VeterinarioId,
                ServicioId = citaRequest.ServicioId,
                FechaHora = citaRequest.FechaHora,
                Estado = EstadoCita.Programada,
                Motivo = citaRequest.Motivo.Trim(),
                Precio = servicio!.Precio
            };
            await _citaDA.Agregar(nuevaCita);

            var citaGuardada = await _citaDA.Obtener(nuevaCita.Id);
            return Resultado<CitaResponse>.Exitoso(Mapeo.Cita(citaGuardada!));
        }

        public async Task<Resultado> Editar(Guid Id, CitaRequest citaRequest)
        {
            var cita = await _citaDA.Obtener(Id);
            if (cita == null)
                return Resultado.Fallido(TipoError.NoEncontrado, $"No existe la cita {Id}");

            if (cita.Estado != EstadoCita.Programada)
                return Resultado.Fallido(TipoError.Validacion, $"Solo se pueden editar citas programadas. Esta cita está {cita.Estado}");

            var errorValidacion = await Validar(citaRequest, idExcluido: Id);
            if (errorValidacion != null)
                return errorValidacion;

            var servicio = await _servicioDA.Obtener(citaRequest.ServicioId);
            cita.MascotaId = citaRequest.MascotaId;
            cita.VeterinarioId = citaRequest.VeterinarioId;
            cita.ServicioId = citaRequest.ServicioId;
            cita.FechaHora = citaRequest.FechaHora;
            cita.Motivo = citaRequest.Motivo.Trim();
            cita.Precio = servicio!.Precio;
            await _citaDA.Guardar();
            return Resultado.Exitoso();
        }

        public async Task<Resultado> Atender(Guid Id, AtenderRequest atenderRequest)
        {
            var cita = await _citaDA.Obtener(Id);
            if (cita == null)
                return Resultado.Fallido(TipoError.NoEncontrado, $"No existe la cita {Id}");

            if (cita.Estado != EstadoCita.Programada)
                return Resultado.Fallido(TipoError.Validacion, $"Solo se puede atender una cita programada. Esta cita está {cita.Estado}");

            cita.Estado = EstadoCita.Atendida;
            cita.Diagnostico = atenderRequest.Diagnostico.Trim();
            await _citaDA.Guardar();
            return Resultado.Exitoso();
        }

        public async Task<Resultado> Cancelar(Guid Id)
        {
            var cita = await _citaDA.Obtener(Id);
            if (cita == null)
                return Resultado.Fallido(TipoError.NoEncontrado, $"No existe la cita {Id}");

            if (cita.Estado != EstadoCita.Programada)
                return Resultado.Fallido(TipoError.Validacion, $"Solo se puede cancelar una cita programada. Esta cita está {cita.Estado}");

            cita.Estado = EstadoCita.Cancelada;
            await _citaDA.Guardar();
            return Resultado.Exitoso();
        }

        public async Task<List<AgendaResponse>> Agenda(DateTime? fecha)
        {
            var fechaAgenda = fecha ?? DateTime.Today;
            return await _citaDA.AgendaDelDia(fechaAgenda);
        }

        public async Task<Resultado<List<IngresoServicioResponse>>> Ingresos(DateTime? desde, DateTime? hasta)
        {
            if (!desde.HasValue || !hasta.HasValue)
                return Resultado<List<IngresoServicioResponse>>.Fallido(TipoError.Validacion, "Debe indicar las fechas desde y hasta");

            if (desde.Value.Date > hasta.Value.Date)
                return Resultado<List<IngresoServicioResponse>>.Fallido(TipoError.Validacion, "La fecha desde no puede ser mayor a la fecha hasta");

            var ingresos = await _citaDA.IngresosPorServicio(desde.Value, hasta.Value);
            return Resultado<List<IngresoServicioResponse>>.Exitoso(ingresos);
        }

        private async Task<Resultado?> Validar(CitaBase datosCita, Guid? idExcluido)
        {
            var mascota = await _mascotaDA.Obtener(datosCita.MascotaId);
            if (mascota is not { Activa: true })
                return Resultado.Fallido(TipoError.Validacion, $"No existe una mascota activa con id {datosCita.MascotaId}");

            var veterinario = await _usuarioDA.Obtener(datosCita.VeterinarioId);
            if (veterinario is not { Activo: true, RolId: 3 })
                return Resultado.Fallido(TipoError.Validacion, "El usuario seleccionado no es un veterinario activo");

            var servicio = await _servicioDA.Obtener(datosCita.ServicioId);
            if (servicio is not { Activo: true })
                return Resultado.Fallido(TipoError.Validacion, $"No existe un servicio activo con id {datosCita.ServicioId}");

            if (await _citaDA.VeterinarioOcupado(datosCita.VeterinarioId, datosCita.FechaHora, idExcluido))
                return Resultado.Fallido(TipoError.Conflicto,
                    $"{veterinario.NombreCompleto} ya tiene una cita programada el {datosCita.FechaHora:dd/MM/yyyy} a las {datosCita.FechaHora:HH:mm}");

            return null;
        }
    }
}
