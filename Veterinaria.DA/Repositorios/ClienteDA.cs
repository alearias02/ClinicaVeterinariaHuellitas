using Microsoft.EntityFrameworkCore;
using Veterinaria.Abstracciones.Entidades;
using Veterinaria.Abstracciones.Interfaces.DA;
using Veterinaria.DA.Contexto;

namespace Veterinaria.DA.Repositorios
{
    public class ClienteDA : IClienteDA
    {
        private readonly VeterinariaContext _veterinariaContext;

        public ClienteDA(VeterinariaContext veterinariaContext)
        {
            _veterinariaContext = veterinariaContext;
        }

        public async Task<List<Cliente>> Obtener(string? buscar)
        {
            var clientes = _veterinariaContext.Clientes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
                clientes = clientes.Where(x => x.Nombre.Contains(buscar) || x.Apellidos.Contains(buscar) || x.Identificacion.Contains(buscar));

            return await clientes.OrderBy(x => x.Apellidos).ThenBy(x => x.Nombre).ToListAsync();
        }

        public async Task<Cliente?> Obtener(Guid Id)
        {
            return await _veterinariaContext.Clientes.FindAsync(Id);
        }

        public async Task<bool> ExisteIdentificacion(string identificacion, Guid? idExcluido = null)
        {
            return await _veterinariaContext.Clientes.AnyAsync(x => x.Identificacion == identificacion && x.Id != idExcluido);
        }

        public async Task<int> ContarMascotas(Guid idCliente)
        {
            return await _veterinariaContext.Mascotas.CountAsync(x => x.ClienteId == idCliente);
        }

        public async Task Agregar(Cliente cliente)
        {
            _veterinariaContext.Clientes.Add(cliente);
            await _veterinariaContext.SaveChangesAsync();
        }

        public async Task Guardar()
        {
            await _veterinariaContext.SaveChangesAsync();
        }

        public async Task Eliminar(Cliente cliente)
        {
            _veterinariaContext.Clientes.Remove(cliente);
            await _veterinariaContext.SaveChangesAsync();
        }
    }
}
