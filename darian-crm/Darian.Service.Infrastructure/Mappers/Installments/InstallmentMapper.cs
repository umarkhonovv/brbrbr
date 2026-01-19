using AutoMapper;
using Darian.Service.Application.DTOs.Installments;
using Darian.Service.Domain.Entities.Installments;

namespace Darian.Service.Infrastructure.Mappers.Installments;

public class InstallmentMapper : Profile
{
    public InstallmentMapper()
    {
        CreateMap<Installment, InstallmentGetDto>();
        CreateMap<InstallmentCreateDto, Installment>();
        CreateMap<InstallmentUpdateDto, Installment>();

        CreateMap<InstallmentAssetCreateDto, InstallmentAsset>();
        CreateMap<InstallmentAssetUpdateDto, InstallmentAsset>().ReverseMap();
        CreateMap<InstallmentAsset, InstallmentAssetGetDto>();
    }
}