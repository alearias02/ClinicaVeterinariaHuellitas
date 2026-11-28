using Microsoft.EntityFrameworkCore;
using Veterinaria.Abstracciones.Entidades;
using Veterinaria.Abstracciones.Interfaces.DA;
using Veterinaria.DA.Contexto;

namespace Veterinaria.DA.Repositorios
{
    public class UsuarioDA : IUsuarioDA
    {
        private readonly VeterinariaContext _veterinariaContext;

        public UsuarioDA(VeterinariaContext veterinariaContext)
        {
            _veterinariaContext = veterinariaContext;
        }

        public async Task<List<Usuario>> Obtener()
        {
            return await _veterinariaContext.Usuarios.Include(x => x.Rol).OrderBy(x => x.NombreCompleto).ToListAsync();
        }

        public async Task<Usuario?> Obtener(Guid Id)
        {
            return await _veterinariaContext.Usuarios.Include(x => x.Rol).FirstOrDefaultAsync(x => x.Id == Id);
        }

        public async Task<Usuario?> ObtenerPorCorreo(string correo)
        {
            return await _veterinariaContext.Usuarios.Include(x => x.Rol).FirstOrDefaultAsync(x => x.Correo == correo);
        }

        public async Task<List<Usuario>> ObtenerVeterinarios()
        {
            return await _veterinariaContext.Usuarios.Include(x => x.Rol)
                .Where(x => x.RolId == 3 && x.Activo)
                .OrderBy(x => x.NombreCompleto)
                .ToListAsync();
        }

        public async Task<bool> ExisteCorreo(string correo, Guid? idExcluido = null)
        {
            return await _veterinariaContext.Usuarios.AnyAsync(x => x.Correo == correo && x.Id != idExcluido);
        }

        public async Task<List<Rol>> ObtenerRoles()
        {
            return await _veterinariaContext.Roles.OrderBy(x => x.Id).ToListAsync();
        }

        public async Task<Rol?> ObtenerRol(int Id)
        {
            return await _veterinariaContext.Roles.FindAsync(Id);
        }

        public async Task Agregar(Usuario usuario)
        {
            _veterinariaContext.Usuarios.Add(usuario);
            await _veterinariaContext.SaveChangesAsync();
        }

        public async Task Guardar()
        {
            await _veterinariaContext.SaveChangesAsync();
        }
    }
}
