using ApiNet10.Application.DTOs;
using ApiNet10.Domain.Entities;
using AutoMapper;

namespace ApiNet10.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Acquisition, AcquisitionResponseDto>();
        CreateMap<AcquisitionHistory, AcquisitionHistoryDto>();
        CreateMap<CreateAcquisitionDto, Acquisition>();
        CreateMap<UpdateAcquisitionDto, Acquisition>();
    }
}
