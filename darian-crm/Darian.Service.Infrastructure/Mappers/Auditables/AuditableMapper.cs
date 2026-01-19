using AutoMapper;
using Darian.Service.Application.DTOs.Auditables;
using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Infrastructure.Mappers.Auditables;

public class AuditableMapper : Profile
{
    public AuditableMapper()
    {
        CreateMap<AuditableEntity, AuditableDto>();

        CreateMap<AuditLog, AuditLogDto>();
    }
}