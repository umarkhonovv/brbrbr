using AutoMapper;
using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Entities.Clients;
using Darian.Service.Domain.Entities.Commons;
using Darian.Service.Domain.Entities.InventoryTransfers;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Domain.Entities.Services;
using Darian.Service.Domain.Entities.Suppliers;
using Darian.Service.Domain.Entities.Users;
using Darian.Service.Domain.Entities.Workers;
using Darian.Service.Domain.Entities.Writeoffs;

namespace Darian.Service.Infrastructure.Mappers.Common;

public class CommonMapper : Profile
{
    public CommonMapper()
    {
        // Request Types
        CreateMap<RequestType, CommonDto>()
            .ReverseMap();

        // Request Statuses
        CreateMap<RequestStatus, CommonDto>()
            .ReverseMap();

        // Service Types
        CreateMap<ServiceType, CommonDto>()
            .ReverseMap();

        // Service Groups
        CreateMap<ServiceGroup, CommonDto>()
            .ReverseMap();

        CreateMap<ClientGroup, CommonDto>()
            .ReverseMap();

        CreateMap<CommonDto, WorkerGroup>()
            .ReverseMap();

        CreateMap<Region, CommonDto>()
            .ReverseMap();

        //USerRoel and UserStatus

        CreateMap<UserRole, CommonDto>()
            .ReverseMap();

        CreateMap<UserStatus, CommonDto>()
            .ReverseMap();

        //Item Brands

        CreateMap<ItemBrand, CommonDto>()
            .ReverseMap();

        // Item Groups
        CreateMap<ItemGroup, CommonDto>()
            .ReverseMap();


        CreateMap<WriteOffReason, CommonDto>()
            .ReverseMap();


        CreateMap<WriteOffStatus, CommonDto>()
            .ReverseMap();

        //Supplier
        CreateMap<Supplier, CommonDto>()
            .ReverseMap();

        //InventoryTransferStatus

        CreateMap<InventoryTransferStatus, CommonDto>()
            .ReverseMap();
        
        //itemModel
        CreateMap<ItemModel, CommonDto>()
            .ReverseMap();

        CreateMap<RequestDraftStatus, CommonDto>();
    }
}