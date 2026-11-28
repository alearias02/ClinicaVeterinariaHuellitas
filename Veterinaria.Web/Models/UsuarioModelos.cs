using System.ComponentModel.DataAnnotations;

namespace Veterinaria.Web.Models;

public class Usuario
{
    public Guid Id { get; set; }

    [Display(Name = "Nombre completo")]
    public string NombreCompleto { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public int RolId { get; set; }

    public string Rol { get; set; } = string.Empty;

    public bool Activo { get; set; }
}

public class UsuarioFormulario
{
    [Required(ErrorMessage = "El nombre completo es obligatorio")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres")]
    [Display(Name = "Nombre completo")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio")]
    [EmailAddress(ErrorMessage = "El correo no es válido")]
    [StringLength(150, ErrorMessage = "El correo no puede pasar de 150 caracteres")]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Seleccione un rol")]
    [Display(Name = "Rol")]
    public int? RolId { get; set; }

    [Required(ErrorMessage = "La contraseña es obligatoria")]
    [StringLength(50, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 50 caracteres")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Contrasena { get; set; } = string.Empty;
}

public class UsuarioEditarFormulario
{
    [Required(ErrorMessage = "El nombre completo es obligatorio")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres")]
    [Display(Name = "Nombre completo")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio")]
    [EmailAddress(ErrorMessage = "El correo no es válido")]
    [StringLength(150, ErrorMessage = "El correo no puede pasar de 150 caracteres")]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Seleccione un rol")]
    [Display(Name = "Rol")]
    public int? RolId { get; set; }

    [StringLength(50, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 50 caracteres")]
    [DataType(DataType.Password)]
    [Display(Name = "Nueva contraseña")]
    public string? Contrasena { get; set; }

    public bool Activo { get; set; } = true;
}

public class Rol
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
}
