using AutoMapper;
using Core.Dto;
using Core.Entidades;

namespace empleadosBackend.Mapper;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        //ReverseMap crea map de compania a dto y de dto a compania
        CreateMap<Compania, CompaniaDto>()
            .ReverseMap();

        CreateMap<Empleado, EmpleadoUpsertDto>().ReverseMap();

        CreateMap<Empleado, EmpleadoReadDto>().ForMember(
            dto => dto.CompaniaNombre, 
            map => map.MapFrom(e => e.Compania.NombreCompania));
    }
}