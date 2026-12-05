using AutoMapper;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.Web.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<ClienteResponse, ClienteActualizarRequest>();
        CreateMap<MascotaResponse, MascotaActualizarRequest>();
        CreateMap<ServicioResponse, ServicioActualizarRequest>();
        CreateMap<CitaResponse, CitaRequest>();
        CreateMap<UsuarioResponse, UsuarioActualizarRequest>()
            .ForMember(d => d.Contrasena, o => o.Ignore());
    }
}
