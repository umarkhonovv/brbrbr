using AutoMapper;
using Darian.Service.Application.DTOs.AuditLogs;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Clients;
using Darian.Service.Domain.Entities.Commons;
using Darian.Service.Domain.Entities.InventoryTransfers;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Entities.Purchases;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Domain.Entities.Services;
using Darian.Service.Domain.Entities.Specifications;
using Darian.Service.Domain.Entities.Users;
using Darian.Service.Domain.Entities.Warehouses;
using Darian.Service.Domain.Entities.Workers;
using Darian.Service.Domain.Entities.Writeoffs;
using Newtonsoft.Json;

namespace Darian.Service.Infrastructure.Mappers.AuditLogs;

public class AuditLogMapper : Profile
{
    public AuditLogMapper()
    {
        CreateMap(typeof(AuditLog), typeof(AuditLogGetDto<>))
            .ForMember("OldValue", opt => opt.MapFrom((src, dest) =>
            {
                var entityType = dest.GetType().GetGenericArguments()[0];
                return string.IsNullOrWhiteSpace(((AuditLog)src).OldValueJson)
                    ? null
                    : JsonConvert.DeserializeObject(((AuditLog)src).OldValueJson, entityType);
            }))
            .ForMember("NewValue", opt => opt.MapFrom((src, dest) =>
            {
                var entityType = dest.GetType().GetGenericArguments()[0];
                return string.IsNullOrWhiteSpace(((AuditLog)src).NewValueJson)
                    ? null
                    : JsonConvert.DeserializeObject(((AuditLog)src).NewValueJson, entityType);
            }));

        CreateMap<BinLocation, AuditableGetDto>();
        CreateMap<BinLocationCell, AuditableGetDto>();
        CreateMap<Branch, AuditableGetDto>();
        CreateMap<Client, AuditableGetDto>();
        CreateMap<InventoryTransfer, AuditableGetDto>();
        CreateMap<Item, AuditableGetDto>();
        CreateMap<ItemWarehouse, AuditableGetDto>();
        CreateMap<PurchaseDocument, AuditableGetDto>();
        CreateMap<ClientRequest, AuditableGetDto>();
        CreateMap<ServiceEntity, AuditableGetDto>();
        CreateMap<Specification, AuditableGetDto>();
        CreateMap<User, AuditableGetDto>();
        CreateMap<Warehouse, AuditableGetDto>();
        CreateMap<Worker, AuditableGetDto>();
        CreateMap<WorkerGroup, AuditableGetDto>();
        CreateMap<WriteOff, AuditableGetDto>();
    }
}