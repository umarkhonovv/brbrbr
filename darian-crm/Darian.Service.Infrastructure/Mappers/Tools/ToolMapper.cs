using AutoMapper;
using Darian.Service.Application.DTOs.Tools;
using Darian.Service.Domain.Entities.Tools;

namespace Darian.Service.Infrastructure.Mappers.Tools;

public class ToolMapper : Profile
{
    public ToolMapper()
    {
        CreateMap<ToolCreateDto, Tool>();
        CreateMap<ToolUpdateDto, Tool>();
        CreateMap<ToolBrandCreateDto, ToolBrand>();
        CreateMap<ToolBrandUpdateDto, ToolBrand>();
        CreateMap<ToolLineCreate, ToolLine>();
        CreateMap<ToolLineCreateDto, ToolLine>();
        CreateMap<ToolLineUpdateDto, ToolLine>();
        CreateMap<ToolAssetCreateDto, ToolAsset>();
        CreateMap<ToolUpdateDto, ToolAsset>();

        CreateMap<ToolAsset, ToolAssetGetDto>();
        CreateMap<ToolBrand, ToolBrandGetDto>();
        CreateMap<Tool, ToolGetDto>()
            .ForMember(desc => desc.BrandName,
                opt => opt.MapFrom(src =>
                    src.Brand != null ? src.Brand.Name : null));

        CreateMap<ToolLine, ToolLineGetDto>()
            .ForMember(desc => desc.ToolName,
                opt => opt.MapFrom(src =>
                    src.Tool != null ? src.Tool.Name : default));

        CreateMap<ToolLine, ToolLineGetDto>()
            .ForMember(desc => desc.ToolCode,
                opt => opt.MapFrom(src =>
                    src.Tool != null ? src.Tool.Code : default));

        CreateMap<ToolLine, ToolLineGetDto>()
            .ForMember(desc => desc.WorkerName,
                opt => opt.MapFrom(src =>
                    src.Tool != null ? src.Worker.Name : default));

        CreateMap<ToolLine, ToolLineGetDto>()
            .ForMember(desc => desc.WorkerCode,
                opt => opt.MapFrom(src =>
                    src.Tool != null ? src.Worker.Code : default));
    }
}
