using Veterinaria.Abstracciones.Entidades;
using Veterinaria.Abstracciones.Interfaces.DA;
using Veterinaria.Abstracciones.Interfaces.Flujo;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.Flujo.Flujos
{
    public class UsuarioFlujo : IUsuarioFlujo
    {
        private readonly IUsuarioDA _usuarioDA;

        public UsuarioFlujo(IUsuarioDA usuarioDA)
        {
            _usuarioDA = usuarioDA;
        }

        public async Task<Resultado<LoginResponse>> Login(LoginRequest login)
        {
            var usuario = await _usuarioDA.ObtenerPorCorreo(login.Correo.Trim().ToLowerInvariant());
            if (usuario == null || !usuario.Activo || usuario.Contrasena != Seguridad.GenerarHash(login.Contrasena))
                return Resultado<LoginResponse>.Fallido(TipoError.NoAutorizado, "Correo o contraseña incorrectos");

            var respuesta = new LoginResponse
            {
                Id = usuario.Id,
                NombreCompleto = usuario.NombreCompleto,
                Correo = usuario.Correo,
                Rol = usuario.Rol?.Nombre ?? string.Empty
            };

            return Resultado<LoginResponse>.Exitoso(respuesta);
        }

        public async Task<List<UsuarioResponse>> Obtener()
        {
            var usuarios = await _usuarioDA.Obtener();
            return usuarios.Select(Mapeo.Usuario).ToList();
        }

        public async Task<Resultado<UsuarioResponse>> Obtener(Guid Id)
        {
            var usuario = await _usuarioDA.Obtener(Id);
            if (usuario == null)
                return Resultado<UsuarioResponse>.Fallido(TipoError.NoEncontrado, $"No existe el usuario {Id}");

            return Resultado<UsuarioResponse>.Exitoso(Mapeo.Usuario(usuario));
        }

        public async Task<List<UsuarioResponse>> ObtenerVeterinarios()
        {
            var veterinarios = await _usuarioDA.ObtenerVeterinarios();
            return veterinarios.Select(Mapeo.Usuario).ToList();
        }

        public async Task<Resultado<UsuarioResponse>> Agregar(UsuarioRequest usuarioRequest)
        {
            var errorValidacion = await Validar(usuarioRequest, idExcluido: null);
            if (errorValidacion != null)
                return Resultado<UsuarioResponse>.Fallido(errorValidacion.Error, errorValidacion.Mensaje);

            var nuevoUsuario = new Usuario
            {
                Id = Guid.NewGuid(),
                NombreCompleto = usuarioRequest.NombreCompleto.Trim(),
                Correo = usuarioRequest.Correo.Trim().ToLowerInvariant(),
                Contrasena = Seguridad.GenerarHash(usuarioRequest.Contrasena),
                RolId = usuarioRequest.RolId,
                Activo = true
            };
            await _usuarioDA.Agregar(nuevoUsuario);

            var usuarioGuardado = await _usuarioDA.Obtener(nuevoUsuario.Id);
            return Resultado<UsuarioResponse>.Exitoso(Mapeo.Usuario(usuarioGuardado!));
        }

        public async Task<Resultado> Editar(Guid Id, UsuarioActualizarRequest usuarioRequest)
        {
            var usuario = await _usuarioDA.Obtener(Id);
            if (usuario == null)
                return Resultado.Fallido(TipoError.NoEncontrado, $"No existe el usuario {Id}");

            var errorValidacion = await Validar(usuarioRequest, idExcluido: Id);
            if (errorValidacion != null)
                return errorValidacion;

            usuario.NombreCompleto = usuarioRequest.NombreCompleto.Trim();
            usuario.Correo = usuarioRequest.Correo.Trim().ToLowerInvariant();
            usuario.RolId = usuarioRequest.RolId;
            usuario.Activo = usuarioRequest.Activo;
            if (!string.IsNullOrWhiteSpace(usuarioRequest.Contrasena))
                usuario.Contrasena = Seguridad.GenerarHash(usuarioRequest.Contrasena);

            await _usuarioDA.Guardar();
            return Resultado.Exitoso();
        }

        public async Task<List<RolResponse>> ObtenerRoles()
        {
            var roles = await _usuarioDA.ObtenerRoles();
            return roles.Select(x => new RolResponse { Id = x.Id, Nombre = x.Nombre }).ToList();
        }

        private async Task<Resultado?> Validar(UsuarioBase datosUsuario, Guid? idExcluido)
        {
            if (await _usuarioDA.ObtenerRol(datosUsuario.RolId) == null)
                return Resultado.Fallido(TipoError.Validacion, $"El rol {datosUsuario.RolId} no existe");

            var correoUsuario = datosUsuario.Correo.Trim().ToLowerInvariant();
            if (await _usuarioDA.ExisteCorreo(correoUsuario, idExcluido))
                return Resultado.Fallido(TipoError.Conflicto, $"Ya existe un usuario con el correo {correoUsuario}");

            return null;
        }
    }
}
