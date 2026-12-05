using Veterinaria.Abstracciones.Entidades;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.Flujo.Flujos
{
    internal static class Mapeo
    {
        public static UsuarioResponse Usuario(Usuario usuario) => new()
        {
            Id = usuario.Id,
            NombreCompleto = usuario.NombreCompleto,
            Correo = usuario.Correo,
            RolId = usuario.RolId,
            Rol = usuario.Rol?.Nombre ?? string.Empty,
            Activo = usuario.Activo
        };

        public static MascotaResponse Mascota(Mascota mascota) => new()
        {
            Id = mascota.Id,
            ClienteId = mascota.ClienteId,
            Cliente = mascota.Cliente != null ? $"{mascota.Cliente.Nombre} {mascota.Cliente.Apellidos}" : string.Empty,
            EspecieId = mascota.EspecieId,
            Especie = mascota.Especie?.Nombre ?? string.Empty,
            Nombre = mascota.Nombre,
            Raza = mascota.Raza,
            Sexo = mascota.Sexo,
            FechaNacimiento = mascota.FechaNacimiento,
            Peso = mascota.Peso,
            Activa = mascota.Activa
        };

        public static ServicioResponse Servicio(Servicio servicio) => new()
        {
            Id = servicio.Id,
            Nombre = servicio.Nombre,
            Descripcion = servicio.Descripcion,
            Precio = servicio.Precio,
            DuracionMinutos = servicio.DuracionMinutos,
            Activo = servicio.Activo
        };

        public static CitaResponse Cita(Cita cita) => new()
        {
            Id = cita.Id,
            MascotaId = cita.MascotaId,
            Mascota = cita.Mascota?.Nombre ?? string.Empty,
            ClienteId = cita.Mascota?.ClienteId ?? Guid.Empty,
            Cliente = cita.Mascota?.Cliente != null ? $"{cita.Mascota.Cliente.Nombre} {cita.Mascota.Cliente.Apellidos}" : string.Empty,
            VeterinarioId = cita.VeterinarioId,
            Veterinario = cita.Veterinario?.NombreCompleto ?? string.Empty,
            ServicioId = cita.ServicioId,
            Servicio = cita.Servicio?.Nombre ?? string.Empty,
            FechaHora = cita.FechaHora,
            Estado = cita.Estado.ToString(),
            Motivo = cita.Motivo,
            Diagnostico = cita.Diagnostico,
            Precio = cita.Precio
        };
    }
}
