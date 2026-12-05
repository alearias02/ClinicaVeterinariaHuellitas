using Veterinaria.Abstracciones.Entidades;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.Abstracciones.Interfaces.DA
{
    public interface IUsuarioDA
    {
        Task<List<Usuario>> Obtener();
        Task<Usuario?> Obtener(Guid Id);
        Task<Usuario?> ObtenerPorCorreo(string correo);
        Task<List<Usuario>> ObtenerVeterinarios();
        Task<bool> ExisteCorreo(string correo, Guid? idExcluido = null);
        Task<List<Rol>> ObtenerRoles();
        Task<Rol?> ObtenerRol(int Id);
        Task Agregar(Usuario usuario);
        Task Guardar();
    }

    public interface IClienteDA
    {
        Task<List<Cliente>> Obtener(string? buscar);
        Task<Cliente?> Obtener(Guid Id);
        Task<bool> ExisteIdentificacion(string identificacion, Guid? idExcluido = null);
        Task<int> ContarMascotas(Guid idCliente);
        Task Agregar(Cliente cliente);
        Task Guardar();
        Task Eliminar(Cliente cliente);
    }

    public interface IMascotaDA
    {
        Task<List<Mascota>> Obtener(Guid? clienteId);
        Task<Mascota?> Obtener(Guid Id);
        Task<int> ContarCitas(Guid idMascota);
        Task<List<Especie>> ObtenerEspecies();
        Task<Especie?> ObtenerEspecie(int Id);
        Task<List<HistorialResponse>> Historial(Guid idMascota);
        Task Agregar(Mascota mascota);
        Task Guardar();
        Task Eliminar(Mascota mascota);
    }

    public interface IServicioDA
    {
        Task<List<Servicio>> Obtener(ServicioFiltro filtro);
        Task<Servicio?> Obtener(int Id);
        Task<bool> ExisteNombre(string nombre, int? idExcluido = null);
        Task<int> ContarCitas(int idServicio);
        Task Agregar(Servicio servicio);
        Task Guardar();
        Task Eliminar(Servicio servicio);
    }

    public interface ICitaDA
    {
        Task<List<Cita>> Obtener(CitaFiltro filtro);
        Task<Cita?> Obtener(Guid Id);
        Task<bool> VeterinarioOcupado(Guid idVeterinario, DateTime fechaHora, Guid? idExcluido = null);
        Task<List<AgendaResponse>> AgendaDelDia(DateTime fecha);
        Task<List<IngresoServicioResponse>> IngresosPorServicio(DateTime desde, DateTime hasta);
        Task Agregar(Cita cita);
        Task Guardar();
    }
}
