using System.ComponentModel.DataAnnotations;

namespace Veterinaria.Web.Models;

public class Cliente
{
    public Guid Id { get; set; }

    [Display(Name = "Identificación")]
    public string Identificacion { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    [Display(Name = "Nombre completo")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Display(Name = "Teléfono")]
    public string Telefono { get; set; } = string.Empty;

    public string? Correo { get; set; }

    [Display(Name = "Dirección")]
    public string? Direccion { get; set; }

    public bool Activo { get; set; }

    [Display(Name = "Mascotas")]
    public int CantidadMascotas { get; set; }
}

public class ClienteFormulario
{
    [Required(ErrorMessage = "La identificación es obligatoria")]
    [StringLength(20, MinimumLength = 9, ErrorMessage = "La identificación debe tener entre 9 y 20 caracteres")]
    [Display(Name = "Identificación")]
    public string Identificacion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 60 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los apellidos son obligatorios")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Los apellidos deben tener entre 2 y 80 caracteres")]
    public string Apellidos { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio")]
    [Phone(ErrorMessage = "El teléfono no es válido")]
    [StringLength(20, ErrorMessage = "El teléfono no puede pasar de 20 caracteres")]
    [Display(Name = "Teléfono")]
    public string Telefono { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "El correo no es válido")]
    [StringLength(150, ErrorMessage = "El correo no puede pasar de 150 caracteres")]
    public string? Correo { get; set; }

    [StringLength(250, ErrorMessage = "La dirección no puede pasar de 250 caracteres")]
    [Display(Name = "Dirección")]
    public string? Direccion { get; set; }

    public bool Activo { get; set; } = true;
}

public class ClienteDetalle
{
    public Cliente Cliente { get; set; } = new();
    public List<Mascota> Mascotas { get; set; } = new();
}
