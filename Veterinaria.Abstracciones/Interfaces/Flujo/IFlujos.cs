using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.Abstracciones.Interfaces.Flujo
{
    public interface IUsuarioFlujo
    {
        Task<Resultado<LoginResponse>> Login(LoginRequest login);
        Task<List<UsuarioResponse>> Obtener();
        Task<Resultado<UsuarioResponse>> Obtener(Guid Id);
        Task<List<UsuarioResponse>> ObtenerVeterinarios();
        Task<Resultado<UsuarioResponse>> Agregar(UsuarioRequest usuario);
        Task<Resultado> Editar(Guid Id, UsuarioActualizarRequest usuario);
        Task<List<RolResponse>> ObtenerRoles();
    }

    public interface IClienteFlujo
    {
        Task<List<ClienteResponse>> Obtener(string? buscar);
        Task<Resultado<ClienteResponse>> Obtener(Guid Id);
        Task<Resultado<ClienteResponse>> Agregar(ClienteRequest cliente);
        Task<Resultado> Editar(Guid Id, ClienteActualizarRequest cliente);
        Task<Resultado> Eliminar(Guid Id);
        Task<Resultado<List<MascotaResponse>>> Mascotas(Guid Id);
    }

    public interface IMascotaFlujo
    {
        Task<List<MascotaResponse>> Obtener(Guid? clienteId);
        Task<Resultado<MascotaResponse>> Obtener(Guid Id);
        Task<Resultado<MascotaResponse>> Agregar(MascotaRequest mascota);
        Task<Resultado> Editar(Guid Id, MascotaActualizarRequest mascota);
        Task<Resultado> Eliminar(Guid Id);
        Task<Resultado<List<HistorialResponse>>> Historial(Guid Id);
        Task<List<EspecieResponse>> ObtenerEspecies();
    }

    public interface IServicioFlujo
    {
        Task<List<ServicioResponse>> Obtener(ServicioFiltro filtro);
        Task<Resultado<ServicioResponse>> Obtener(int Id);
        Task<Resultado<ServicioResponse>> Agregar(ServicioRequest servicio);
        Task<Resultado> Editar(int Id, ServicioActualizarRequest servicio);
        Task<Resultado> Eliminar(int Id);
    }

    public interface ICitaFlujo
    {
        Task<List<CitaResponse>> Obtener(CitaFiltro filtro);
        Task<Resultado<CitaResponse>> Obtener(Guid Id);
        Task<Resultado<CitaResponse>> Agregar(CitaRequest cita);
        Task<Resultado> Editar(Guid Id, CitaRequest cita);
        Task<Resultado> Atender(Guid Id, AtenderRequest atender);
        Task<Resultado> Cancelar(Guid Id);
        Task<List<AgendaResponse>> Agenda(DateTime? fecha);
        Task<Resultado<List<IngresoServicioResponse>>> Ingresos(DateTime? desde, DateTime? hasta);
    }
}
