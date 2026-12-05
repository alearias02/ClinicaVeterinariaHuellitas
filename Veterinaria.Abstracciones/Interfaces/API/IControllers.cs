using Microsoft.AspNetCore.Mvc;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.Abstracciones.Interfaces.API
{
    public interface IUsuarioController
    {
        Task<IActionResult> Login(LoginRequest login);
        Task<IActionResult> Obtener();
        Task<IActionResult> Obtener(Guid Id);
        Task<IActionResult> Agregar(UsuarioRequest usuario);
        Task<IActionResult> Editar(Guid Id, UsuarioActualizarRequest usuario);
        Task<IActionResult> Veterinarios();
    }

    public interface IRolController
    {
        Task<IActionResult> Obtener();
    }

    public interface IClienteController
    {
        Task<IActionResult> Obtener(string? buscar);
        Task<IActionResult> Obtener(Guid Id);
        Task<IActionResult> Agregar(ClienteRequest cliente);
        Task<IActionResult> Editar(Guid Id, ClienteActualizarRequest cliente);
        Task<IActionResult> Eliminar(Guid Id);
        Task<IActionResult> Mascotas(Guid Id);
    }

    public interface IMascotaController
    {
        Task<IActionResult> Obtener(Guid? clienteId);
        Task<IActionResult> Obtener(Guid Id);
        Task<IActionResult> Agregar(MascotaRequest mascota);
        Task<IActionResult> Editar(Guid Id, MascotaActualizarRequest mascota);
        Task<IActionResult> Eliminar(Guid Id);
        Task<IActionResult> Historial(Guid Id);
    }

    public interface IEspecieController
    {
        Task<IActionResult> Obtener();
    }

    public interface IServicioController
    {
        Task<IActionResult> Obtener(ServicioFiltro filtro);
        Task<IActionResult> Obtener(int Id);
        Task<IActionResult> Agregar(ServicioRequest servicio);
        Task<IActionResult> Editar(int Id, ServicioActualizarRequest servicio);
        Task<IActionResult> Eliminar(int Id);
    }

    public interface ICitaController
    {
        Task<IActionResult> Obtener(CitaFiltro filtro);
        Task<IActionResult> Obtener(Guid Id);
        Task<IActionResult> Agregar(CitaRequest cita);
        Task<IActionResult> Editar(Guid Id, CitaRequest cita);
        Task<IActionResult> Atender(Guid Id, AtenderRequest atender);
        Task<IActionResult> Cancelar(Guid Id);
        Task<IActionResult> Agenda(DateTime? fecha);
        Task<IActionResult> Ingresos(DateTime? desde, DateTime? hasta);
    }
}
