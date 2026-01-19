using AutoMapper;
using Darian.Service.Application.DTOs.Warehouses;
using Darian.Service.Domain.Entities.Warehouses;

namespace Darian.Service.Infrastructure.Mappers.Warehouses;

public class WarehousesMapper : Profile
{
    public WarehousesMapper()
    {
        //Warehouses Create
        CreateMap<Warehouse, WarehouseCreateDto>()
            .ReverseMap();

        //Bin Locations Create
        CreateMap<BinLocation, BinLocationCreateDto>()
            .ReverseMap();

        //Bin Location Cells Create
        CreateMap<BinLocationCell, BinLocationCellCreateDto>()
            .ReverseMap();

        CreateMap<Warehouse, WarehouseGetDto>();
        CreateMap<BinLocation, BinLocationGetDto>()
            .ConstructUsing((src, context) => new BinLocationGetDto
            {
                WarehouseName = src.Warehouse?.Name
            });

        CreateMap<BinLocationCell, BinLocationCellsGetDto>()
            .ConstructUsing((src, context) => new BinLocationCellsGetDto
            {
                BinLocationName = src.BinLocation?.Name
            });
    }
}