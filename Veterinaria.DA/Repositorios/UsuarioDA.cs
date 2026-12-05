using Microsoft.EntityFrameworkCore;
using Veterinaria.Abstracciones.Entidades;
using Veterinaria.Abstracciones.Interfaces.DA;
using Veterinaria.DA.Contexto;

namespace Veterinaria.DA.Repositorios
{
    public class UsuarioDA : IUsuarioDA
    {
        private readonly VeterinariaContext _contexto;

        public UsuarioDA(VeterinariaContext contexto)
        {
            _contexto = contexto;
        }

        public async Task<List<Usuario>> Obtener()
        {
            return await _contexto.Usuarios.Include(u => u.Rol).OrderBy(u => u.NombreCompleto).ToListAsync();
        }

        public async Task<Usuario?> Obtener(Guid Id)
        {
            return await _contexto.Usuarios.Include(u => u.Rol).FirstOrDefaultAsync(u => u.Id == Id);
        }

        public async Task<Usuario?> ObtenerPorCorreo(string correo)
        {
            return await _contexto.Usuarios.Include(u => u.Rol).FirstOrDefaultAsync(u => u.Correo == correo);
        }

        public async Task<List<Usuario>> ObtenerVeterinarios()
        {
            return await _contexto.Usuarios.Include(u => u.Rol)
                .Where(u => u.RolId == 3 && u.Activo)
                .OrderBy(u => u.NombreCompleto)
                .ToListAsync();
        }

        public async Task<bool> ExisteCorreo(string correo, Guid? idExcluido = null)
        {
            return await _contexto.Usuarios.AnyAsync(u => u.Correo == correo && u.Id != idExcluido);
        }

        public async Task<List<Rol>> ObtenerRoles()
        {
            return await _contexto.Roles.OrderBy(u => u.Id).ToListAsync();
        }

        public async Task<Rol?> ObtenerRol(int Id)
        {
            return await _contexto.Roles.FindAsync(Id);
        }

        public async Task Agregar(Usuario usuario)
        {
            _contexto.Usuarios.Add(usuario);
            await _contexto.SaveChangesAsync();
        }

        public async Task Guardar()
        {
            await _contexto.SaveChangesAsync();
        }
    }
}
