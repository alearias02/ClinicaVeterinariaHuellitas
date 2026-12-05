using Veterinaria.Abstracciones.Entidades;
using Veterinaria.Abstracciones.Interfaces.DA;
using Veterinaria.Abstracciones.Interfaces.Flujo;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.Flujo.Flujos
{
    public class ServicioFlujo : IServicioFlujo
    {
        private readonly IServicioDA _servicioDA;

        public ServicioFlujo(IServicioDA servicioDA)
        {
            _servicioDA = servicioDA;
        }

        public async Task<List<ServicioResponse>> Obtener(ServicioFiltro filtro)
        {
            var servicios = await _servicioDA.Obtener(filtro);
            return servicios.Select(Mapeo.Servicio).ToList();
        }

        public async Task<Resultado<ServicioResponse>> Obtener(int Id)
        {
            var servicio = await _servicioDA.Obtener(Id);
            return servicio == null
                ? Resultado<ServicioResponse>.Fallido(TipoError.NoEncontrado, $"No existe el servicio {Id}")
                : Resultado<ServicioResponse>.Exitoso(Mapeo.Servicio(servicio));
        }

        public async Task<Resultado<ServicioResponse>> Agregar(ServicioRequest servicioRequest)
        {
            var nombreServicio = servicioRequest.Nombre.Trim();
            if (await _servicioDA.ExisteNombre(nombreServicio))
                return Resultado<ServicioResponse>.Fallido(TipoError.Conflicto, $"Ya existe el servicio '{nombreServicio}'");

            var nuevoServicio = new Servicio
            {
                Nombre = nombreServicio,
                Descripcion = string.IsNullOrWhiteSpace(servicioRequest.Descripcion) ? null : servicioRequest.Descripcion.Trim(),
                Precio = servicioRequest.Precio,
                DuracionMinutos = servicioRequest.DuracionMinutos,
                Activo = true
            };
            await _servicioDA.Agregar(nuevoServicio);
            return Resultado<ServicioResponse>.Exitoso(Mapeo.Servicio(nuevoServicio));
        }

        public async Task<Resultado> Editar(int Id, ServicioActualizarRequest servicioRequest)
        {
            var servicio = await _servicioDA.Obtener(Id);
            if (servicio == null)
                return Resultado.Fallido(TipoError.NoEncontrado, $"No existe el servicio {Id}");

            var nombreServicio = servicioRequest.Nombre.Trim();
            if (await _servicioDA.ExisteNombre(nombreServicio, Id))
                return Resultado.Fallido(TipoError.Conflicto, $"Ya existe el servicio '{nombreServicio}'");

            servicio.Nombre = nombreServicio;
            servicio.Descripcion = string.IsNullOrWhiteSpace(servicioRequest.Descripcion) ? null : servicioRequest.Descripcion.Trim();
            servicio.Precio = servicioRequest.Precio;
            servicio.DuracionMinutos = servicioRequest.DuracionMinutos;
            servicio.Activo = servicioRequest.Activo;
            await _servicioDA.Guardar();
            return Resultado.Exitoso();
        }

        public async Task<Resultado> Eliminar(int Id)
        {
            var servicio = await _servicioDA.Obtener(Id);
            if (servicio == null)
                return Resultado.Fallido(TipoError.NoEncontrado, $"No existe el servicio {Id}");

            var cantidadCitas = await _servicioDA.ContarCitas(Id);
            if (cantidadCitas > 0)
                return Resultado.Fallido(TipoError.Conflicto,
                    $"No se puede eliminar '{servicio.Nombre}': tiene {cantidadCitas} cita(s) asociadas. Puede marcarlo como inactivo");

            await _servicioDA.Eliminar(servicio);
            return Resultado.Exitoso();
        }
    }
}
