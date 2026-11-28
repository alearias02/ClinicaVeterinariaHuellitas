using Veterinaria.Abstracciones.Entidades;
using Veterinaria.Abstracciones.Interfaces.DA;
using Veterinaria.Abstracciones.Interfaces.Flujo;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.Flujo.Flujos
{
    public class ClienteFlujo : IClienteFlujo
    {
        private readonly IClienteDA _clienteDA;
        private readonly IMascotaDA _mascotaDA;

        public ClienteFlujo(IClienteDA clienteDA, IMascotaDA mascotaDA)
        {
            _clienteDA = clienteDA;
            _mascotaDA = mascotaDA;
        }

        public async Task<List<ClienteResponse>> Obtener(string? buscar)
        {
            var clientes = await _clienteDA.Obtener(buscar?.Trim());
            var listaClientes = new List<ClienteResponse>();
            foreach (var cliente in clientes)
                listaClientes.Add(await Mapear(cliente));
            return listaClientes;
        }

        public async Task<Resultado<ClienteResponse>> Obtener(Guid Id)
        {
            var cliente = await _clienteDA.Obtener(Id);
            if (cliente == null)
                return Resultado<ClienteResponse>.Fallido(TipoError.NoEncontrado, $"No existe el cliente {Id}");

            return Resultado<ClienteResponse>.Exitoso(await Mapear(cliente));
        }

        public async Task<Resultado<ClienteResponse>> Agregar(ClienteRequest clienteRequest)
        {
            var identificacion = clienteRequest.Identificacion.Trim();
            if (await _clienteDA.ExisteIdentificacion(identificacion))
                return Resultado<ClienteResponse>.Fallido(TipoError.Conflicto, $"Ya existe un cliente con la identificación {identificacion}");

            var nuevoCliente = new Cliente { Id = Guid.NewGuid(), Activo = true };
            PasarDatos(clienteRequest, nuevoCliente);
            await _clienteDA.Agregar(nuevoCliente);
            return Resultado<ClienteResponse>.Exitoso(await Mapear(nuevoCliente));
        }

        public async Task<Resultado> Editar(Guid Id, ClienteActualizarRequest clienteRequest)
        {
            var cliente = await _clienteDA.Obtener(Id);
            if (cliente == null)
                return Resultado.Fallido(TipoError.NoEncontrado, $"No existe el cliente {Id}");

            var identificacion = clienteRequest.Identificacion.Trim();
            if (await _clienteDA.ExisteIdentificacion(identificacion, Id))
                return Resultado.Fallido(TipoError.Conflicto, $"Ya existe un cliente con la identificación {identificacion}");

            PasarDatos(clienteRequest, cliente);
            cliente.Activo = clienteRequest.Activo;
            await _clienteDA.Guardar();
            return Resultado.Exitoso();
        }

        public async Task<Resultado> Eliminar(Guid Id)
        {
            var cliente = await _clienteDA.Obtener(Id);
            if (cliente == null)
                return Resultado.Fallido(TipoError.NoEncontrado, $"No existe el cliente {Id}");

            var cantidadMascotas = await _clienteDA.ContarMascotas(Id);
            if (cantidadMascotas > 0)
                return Resultado.Fallido(TipoError.Conflicto,
                    $"No se puede eliminar a {cliente.Nombre} {cliente.Apellidos}: tiene {cantidadMascotas} mascota(s) registradas. Puede marcarlo como inactivo");

            await _clienteDA.Eliminar(cliente);
            return Resultado.Exitoso();
        }

        public async Task<Resultado<List<MascotaResponse>>> Mascotas(Guid Id)
        {
            var cliente = await _clienteDA.Obtener(Id);
            if (cliente == null)
                return Resultado<List<MascotaResponse>>.Fallido(TipoError.NoEncontrado, $"No existe el cliente {Id}");

            var mascotas = await _mascotaDA.Obtener(clienteId: Id);
            return Resultado<List<MascotaResponse>>.Exitoso(mascotas.Select(Mapeo.Mascota).ToList());
        }

        private static void PasarDatos(ClienteBase origen, Cliente destino)
        {
            destino.Identificacion = origen.Identificacion.Trim();
            destino.Nombre = origen.Nombre.Trim();
            destino.Apellidos = origen.Apellidos.Trim();
            destino.Telefono = origen.Telefono.Trim();
            destino.Correo = string.IsNullOrWhiteSpace(origen.Correo) ? null : origen.Correo.Trim().ToLowerInvariant();
            destino.Direccion = string.IsNullOrWhiteSpace(origen.Direccion) ? null : origen.Direccion.Trim();
        }

        private async Task<ClienteResponse> Mapear(Cliente cliente) => new()
        {
            Id = cliente.Id,
            Identificacion = cliente.Identificacion,
            Nombre = cliente.Nombre,
            Apellidos = cliente.Apellidos,
            NombreCompleto = $"{cliente.Nombre} {cliente.Apellidos}",
            Telefono = cliente.Telefono,
            Correo = cliente.Correo,
            Direccion = cliente.Direccion,
            Activo = cliente.Activo,
            CantidadMascotas = await _clienteDA.ContarMascotas(cliente.Id)
        };
    }
}
