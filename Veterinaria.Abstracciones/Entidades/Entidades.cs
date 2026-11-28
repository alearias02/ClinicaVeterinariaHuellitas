namespace Veterinaria.Abstracciones.Entidades
{
    public enum EstadoCita
    {
        Programada = 1,
        Atendida = 2,
        Cancelada = 3
    }

    public class Rol
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }

    public class Usuario
    {
        public Guid Id { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
        public int RolId { get; set; }
        public Rol? Rol { get; set; }
        public bool Activo { get; set; } = true;
    }

    public class Cliente
    {
        public Guid Id { get; set; }
        public string Identificacion { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string? Correo { get; set; }
        public string? Direccion { get; set; }
        public bool Activo { get; set; } = true;
    }

    public class Especie
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }

    public class Mascota
    {
        public Guid Id { get; set; }
        public Guid ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
        public int EspecieId { get; set; }
        public Especie? Especie { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Raza { get; set; }
        public string Sexo { get; set; } = string.Empty;
        public DateTime? FechaNacimiento { get; set; }
        public decimal? Peso { get; set; }
        public bool Activa { get; set; } = true;
    }

    public class Servicio
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int DuracionMinutos { get; set; }
        public bool Activo { get; set; } = true;
    }

    public class Cita
    {
        public Guid Id { get; set; }
        public Guid MascotaId { get; set; }
        public Mascota? Mascota { get; set; }
        public Guid VeterinarioId { get; set; }
        public Usuario? Veterinario { get; set; }
        public int ServicioId { get; set; }
        public Servicio? Servicio { get; set; }
        public DateTime FechaHora { get; set; }
        public EstadoCita Estado { get; set; } = EstadoCita.Programada;
        public string Motivo { get; set; } = string.Empty;
        public string? Diagnostico { get; set; }
        public decimal Precio { get; set; }
    }
}
