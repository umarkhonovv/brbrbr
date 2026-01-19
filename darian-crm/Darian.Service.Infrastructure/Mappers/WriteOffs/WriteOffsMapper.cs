using AutoMapper;
using Darian.Service.Application.DTOs.Workers;
using Darian.Service.Application.DTOs.WriteOffs;
using Darian.Service.Domain.Entities.Writeoffs;

namespace Darian.Service.Infrastructure.Mappers.WriteOffs;

public class WriteOffsMapper : Profile
{
    public WriteOffsMapper()
    {
        CreateMap<WriteOffCreateDto, WriteOff>()
            .ReverseMap();

        CreateMap<WriteOffReasonCreateDto, WriteOffReason>().ReverseMap();
    }
}