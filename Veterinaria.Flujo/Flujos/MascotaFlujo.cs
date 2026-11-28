using Veterinaria.Abstracciones.Entidades;
using Veterinaria.Abstracciones.Interfaces.DA;
using Veterinaria.Abstracciones.Interfaces.Flujo;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.Flujo.Flujos
{
    public class MascotaFlujo : IMascotaFlujo
    {
        private readonly IMascotaDA _mascotaDA;
        private readonly IClienteDA _clienteDA;

        public MascotaFlujo(IMascotaDA mascotaDA, IClienteDA clienteDA)
        {
            _mascotaDA = mascotaDA;
            _clienteDA = clienteDA;
        }

        public async Task<List<MascotaResponse>> Obtener(Guid? clienteId)
        {
            var mascotas = await _mascotaDA.Obtener(clienteId: clienteId);
            return mascotas.Select(Mapeo.Mascota).ToList();
        }

        public async Task<Resultado<MascotaResponse>> Obtener(Guid Id)
        {
            var mascota = await _mascotaDA.Obtener(Id);
            if (mascota == null)
                return Resultado<MascotaResponse>.Fallido(TipoError.NoEncontrado, $"No existe la mascota {Id}");

            return Resultado<MascotaResponse>.Exitoso(Mapeo.Mascota(mascota));
        }

        public async Task<Resultado<MascotaResponse>> Agregar(MascotaRequest mascotaRequest)
        {
            var errorValidacion = await Validar(mascotaRequest);
            if (errorValidacion != null)
                return Resultado<MascotaResponse>.Fallido(errorValidacion.Error, errorValidacion.Mensaje);

            var nuevaMascota = new Mascota { Id = Guid.NewGuid(), Activa = true };
            PasarDatos(mascotaRequest, nuevaMascota);
            await _mascotaDA.Agregar(nuevaMascota);

            var mascotaGuardada = await _mascotaDA.Obtener(nuevaMascota.Id);
            return Resultado<MascotaResponse>.Exitoso(Mapeo.Mascota(mascotaGuardada!));
        }

        public async Task<Resultado> Editar(Guid Id, MascotaActualizarRequest mascotaRequest)
        {
            var mascota = await _mascotaDA.Obtener(Id);
            if (mascota == null)
                return Resultado.Fallido(TipoError.NoEncontrado, $"No existe la mascota {Id}");

            var errorValidacion = await Validar(mascotaRequest);
            if (errorValidacion != null)
                return errorValidacion;

            PasarDatos(mascotaRequest, mascota);
            mascota.Activa = mascotaRequest.Activa;
            await _mascotaDA.Guardar();
            return Resultado.Exitoso();
        }

        public async Task<Resultado> Eliminar(Guid Id)
        {
            var mascota = await _mascotaDA.Obtener(Id);
            if (mascota == null)
                return Resultado.Fallido(TipoError.NoEncontrado, $"No existe la mascota {Id}");

            var cantidadCitas = await _mascotaDA.ContarCitas(Id);
            if (cantidadCitas > 0)
                return Resultado.Fallido(TipoError.Conflicto,
                    $"No se puede eliminar a {mascota.Nombre}: tiene {cantidadCitas} cita(s) registradas. Puede marcarla como inactiva");

            await _mascotaDA.Eliminar(mascota);
            return Resultado.Exitoso();
        }

        public async Task<Resultado<List<HistorialResponse>>> Historial(Guid Id)
        {
            var mascota = await _mascotaDA.Obtener(Id);
            if (mascota == null)
                return Resultado<List<HistorialResponse>>.Fallido(TipoError.NoEncontrado, $"No existe la mascota {Id}");

            var historial = await _mascotaDA.Historial(Id);
            return Resultado<List<HistorialResponse>>.Exitoso(historial);
        }

        public async Task<List<EspecieResponse>> ObtenerEspecies()
        {
            var especies = await _mascotaDA.ObtenerEspecies();
            return especies.Select(x => new EspecieResponse { Id = x.Id, Nombre = x.Nombre }).ToList();
        }

        private async Task<Resultado?> Validar(MascotaBase datosMascota)
        {
            if (await _clienteDA.Obtener(datosMascota.ClienteId) == null)
                return Resultado.Fallido(TipoError.Validacion, $"El cliente {datosMascota.ClienteId} no existe");

            if (await _mascotaDA.ObtenerEspecie(datosMascota.EspecieId) == null)
                return Resultado.Fallido(TipoError.Validacion, $"La especie {datosMascota.EspecieId} no existe");

            if (datosMascota.FechaNacimiento.HasValue && datosMascota.FechaNacimiento.Value.Date > DateTime.Today)
                return Resultado.Fallido(TipoError.Validacion, "La fecha de nacimiento no puede ser futura");

            return null;
        }

        private static void PasarDatos(MascotaBase origen, Mascota destino)
        {
            destino.ClienteId = origen.ClienteId;
            destino.EspecieId = origen.EspecieId;
            destino.Nombre = origen.Nombre.Trim();
            destino.Raza = string.IsNullOrWhiteSpace(origen.Raza) ? null : origen.Raza.Trim();
            destino.Sexo = origen.Sexo;
            destino.FechaNacimiento = origen.FechaNacimiento?.Date;
            destino.Peso = origen.Peso;
        }
    }
}
