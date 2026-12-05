using Microsoft.EntityFrameworkCore;
using Veterinaria.Abstracciones.Entidades;
using Veterinaria.Abstracciones.Interfaces.DA;
using Veterinaria.DA.Contexto;

namespace Veterinaria.DA.Repositorios
{
    public class ClienteDA : IClienteDA
    {
        private readonly VeterinariaContext _contexto;

        public ClienteDA(VeterinariaContext contexto)
        {
            _contexto = contexto;
        }

        public async Task<List<Cliente>> Obtener(string? buscar)
        {
            var consulta = _contexto.Clientes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
                consulta = consulta.Where(c => c.Nombre.Contains(buscar) || c.Apellidos.Contains(buscar) || c.Identificacion.Contains(buscar));

            return await consulta.OrderBy(c => c.Apellidos).ThenBy(c => c.Nombre).ToListAsync();
        }

        public async Task<Cliente?> Obtener(Guid Id)
        {
            return await _contexto.Clientes.FindAsync(Id);
        }

        public async Task<bool> ExisteIdentificacion(string identificacion, Guid? idExcluido = null)
        {
            return await _contexto.Clientes.AnyAsync(c => c.Identificacion == identificacion && c.Id != idExcluido);
        }

        public async Task<int> ContarMascotas(Guid idCliente)
        {
            return await _contexto.Mascotas.CountAsync(c => c.ClienteId == idCliente);
        }

        public async Task Agregar(Cliente cliente)
        {
            _contexto.Clientes.Add(cliente);
            await _contexto.SaveChangesAsync();
        }

        public async Task Guardar()
        {
            await _contexto.SaveChangesAsync();
        }

        public async Task Eliminar(Cliente cliente)
        {
            _contexto.Clientes.Remove(cliente);
            await _contexto.SaveChangesAsync();
        }
    }
}
