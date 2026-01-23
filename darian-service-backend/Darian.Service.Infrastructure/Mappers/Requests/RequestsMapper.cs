using AutoMapper;
using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Entities.Requests;

namespace Darian.Service.Infrastructure.Mappers.Requests;

public class RequestsMapper : Profile
{
    public RequestsMapper()
    {
        CreateMap<ClientRequest, RequestCreateDto>().ReverseMap();
        CreateMap<RequestAssetKeys, RequestAssetKeysDto>().ReverseMap();

        CreateMap<ClientRequest, RequestGetDto>()
            .ForMember(deset => deset.RequestType,
                opt => opt.MapFrom(src => src.RequestType != null ? src.RequestType.Name : null))
            .ForMember(dest => dest.RequestStatus,
                opt => opt.MapFrom(src => src.RequestStatus != null ? src.RequestStatus.Name : null))
            .ForMember(dest => dest.ClientName,
                opt => opt.MapFrom(src => src.Client != null ? src.Client.CardName : null))
            .ForMember(deset => deset.ClientAddress,
                opt => opt.MapFrom(src => src.RequestType != null ? src.Client.Address : null))
            .ForMember(dest => dest.ClientPhoneNumber,
                opt => opt.MapFrom(src => src.RequestStatus != null ? src.Client.PhoneNumber : null))
            .ForMember(dest => dest.ClientPhoneNumber1,
                opt => opt.MapFrom(src => src.Client != null ? src.Client.PhoneNumber1 : null))
            .ForMember(dest => dest.ClientPhoneNumber2,
                opt => opt.MapFrom(src => src.RequestStatus != null ? src.Client.PhoneNumber2 : null))
            .ForMember(dest => dest.ClientPhoneNumber3,
                opt => opt.MapFrom(src => src.Client != null ? src.Client.PhoneNumber3 : null))
            .ForMember(deset => deset.ServiceName,
                opt => opt.MapFrom(src => src.ServiceEntity != null ? src.ServiceEntity.Name : null))
            .ForMember(dest => dest.ServiceTypeId,
                opt => opt.MapFrom(src => (decimal?)(src.ServiceEntity != null ? src.ServiceEntity.ServiceTypeId : null)))
            .ForMember(dest => dest.ServiceType,
                opt => opt.MapFrom(src => src.ServiceEntity != null && src.ServiceEntity.ServiceType != null ? src.ServiceEntity.Name : null))
            .ForMember(dest => dest.BranchName,
                opt => opt.MapFrom(src => src.Branch != null ? src.Branch.Name : null))
            .ForMember(dest => dest.WorkerName,
                opt => opt.MapFrom(src => src.Worker != null ? src.Worker.Name : null))
            .ForMember(deset => deset.ItemName,
                opt => opt.MapFrom(src => src.Item != null && src.Item.Group != null ? src.Item.Group.Name : src.ItemGroup))
            .ForMember(dest => dest.Brand,
                opt => opt.MapFrom(src => src.Item != null && src.Item.Brand != null ? src.Item.Brand.Name : src.ItemBrand))
            .ForMember(dest => dest.Model,
                opt => opt.MapFrom(src => src.Item != null ? src.Item.Model : src.ItemModel))
            .ForMember(dest => dest.ServiceType,
                opt => opt.MapFrom(src => src.ServiceEntity != null ? src.ServiceEntity.ServiceType.Name : null))
            .ForMember(dest => dest.DocDate,
                opt => opt.MapFrom(src => src.DocDate.ToString("dd.MM.yyyy")))
            .ForMember(dest => dest.DueDate,
                opt => opt.MapFrom(src => src.DueDate.ToString("dd.MM.yyyy")))
            .ForMember(dest => dest.SaleDate,
                opt => opt.MapFrom(src => src.SaleDate.ToString("dd.MM.yyyy")))
            .ForMember(dest => dest.CreatedByUser,
                opt => opt.MapFrom(src => src.CreatedByWho))
            .ForMember(dest => dest.ServiceGroupId,
                opt => opt.MapFrom(src => src.ServiceEntity != null ? src.ServiceEntity.ServiceGroupId : default))
            .ForMember(dest => dest.ServiceGroupName,
                opt => opt.MapFrom(src => src.ServiceEntity != null && src.ServiceEntity.ServiceGroup != null? src.ServiceEntity.ServiceGroup.Name : default))
            .ForMember(dest => dest.ModifiedTime,
                opt => opt.MapFrom(src => src.ModifiedTime.Value.ToString("dd.MM.yyyy")))
            .ForMember(dest => dest.CloseTime,
                opt => opt.MapFrom(src => src.CloseTime != null
                    ? src.CloseTime.Value.ToOffset(TimeSpan.FromHours(5)).ToString("dd.MM.yyyy HH:mm:ss") : null))
            .ForMember(dest => dest.InventoryTransferIds,
                opt => opt.MapFrom(src => src.InventoryTransfers.Select(it => it.Id).ToList()));

        CreateMap<ClientRequestComment, RequestCommentGetDto>()
            .ForMember(dest => dest.UserName,
                opt => opt.MapFrom(src => src.User != null
                    ? src.User.UserName : null))
            .ForMember(dest => dest.FirstName,
                opt => opt.MapFrom(src => src.User != null
                    ? src.User.FirstName : null))
            .ForMember(dest => dest.LastName,
                opt => opt.MapFrom(src => src.User != null
                    ? src.User.LastName : null))
            .ForMember(dest => dest.PostTime,
                opt => opt.MapFrom(src => 
                    src.PostTime.ToOffset(TimeSpan.FromHours(5)).ToString("dd-MM-yyyy HH:mm:ss")))
            .ForMember(dest => dest.RequestId,
                opt => opt.MapFrom(src => src.ClientRequestId));

        CreateMap<RequestCommentCreateDto, ClientRequestComment>()
            .AfterMap((src, dest) =>
            {
                dest.ClientRequestId = src.RequestId;
            });

        CreateMap<RequestDraftCreateDto, ClientRequestDraft>();
        CreateMap<RequestDraftUpdateDto, ClientRequestDraft>();

        CreateMap<ClientRequestDraft, RequestDraftGetDto>()
            .ForMember(dest => dest.ClientCardCode,
                opt => opt.MapFrom(src => src.Client != null
                    ? src.Client.CardCode
                    : null))
            .ForMember(dest => dest.ClientCardName,
                opt => opt.MapFrom(src => src.Client != null
                    ? src.Client.CardName
                    : null))
            .ForMember(dest => dest.ClientCardType,
                opt => opt.MapFrom(src => src.Client != null
                    ? src.Client.CardType.ToString()
                    : null))
            .ForMember(dest => dest.ClientAddress,
                opt => opt.MapFrom(src => src.Client != null
                    ? src.Client.Address
                    : null))
            .ForMember(dest => dest.ClientPhoneNumber,
                opt => opt.MapFrom(src => src.Client != null
                    ? src.Client.PhoneNumber
                    : null))
            .ForMember(dest => dest.ItemGroup,
                opt => opt.MapFrom(src => src.ItemGroup != null
                    ? src.ItemGroup.Name
                    : null))
            .ForMember(dest => dest.ItemBrand,
                opt => opt.MapFrom(src => src.ItemBrand != null
                    ? src.ItemBrand.Name
                    : null))
            .ForMember(dest => dest.RequestDraftStatus,
                opt => opt.MapFrom(src => src.RequestDraftStatus != null
                    ? src.RequestDraftStatus.Name
                    : null))
            .ForMember(dest => dest.CloseTime,
                opt => opt.MapFrom(src => src.CloseTime != null
                    ? src.CloseTime.Value.ToOffset(TimeSpan.FromHours(5)).ToString("dd.MM.yyyy HH:mm:ss") : null))
            ;

        CreateMap<ClientRequestDraftComment, RequestDraftCommentGetDto>()
            .ForMember(dest => dest.FirstName,
                opt => opt.MapFrom(src => src.User != null
                    ? src.User.FirstName
                    : null))
            .ForMember(dest => dest.LastName,
                opt => opt.MapFrom(src => src.User != null
                    ? src.User.LastName
                    : null))
            .ForMember(dest => dest.UserName,
                opt => opt.MapFrom(src => src.User != null
                    ? src.User.UserName
                    : null))
            .ForMember(dest => dest.RequestDraftId,
                opt => opt.MapFrom(src => src.ClientRequestDraftId))
            .ForMember(dest => dest.PostTime,
                opt => opt.MapFrom(src => src.PostTime
                    .ToOffset(TimeSpan.FromHours(5))
                    .ToString("dd-MM-yyyy HH:mm:ss")))
            ;

        CreateMap<RequestDraftCommentCreateDto, ClientRequestDraftComment>()
            .AfterMap((dest, src) =>
            {
                src.ClientRequestDraftId = dest.RequestDraftId;
            });

        CreateMap<ClientRequestDraftComment, RequestDraftCommentGetDto>()
            .ForMember(dest => dest.UserName,
                opt => opt.MapFrom(src => src.User != null
                    ? src.User.UserName : null))
            .ForMember(dest => dest.FirstName,
                opt => opt.MapFrom(src => src.User != null
                    ? src.User.FirstName : null))
            .ForMember(dest => dest.LastName,
                opt => opt.MapFrom(src => src.User != null
                    ? src.User.LastName : null))
            .ForMember(dest => dest.PostTime,
                opt => opt.MapFrom(src =>
                    src.PostTime.ToOffset(TimeSpan.FromHours(5)).ToString("dd-MM-yyyy HH:mm:ss")))
            .ForMember(dest => dest.RequestDraftId,
                opt => opt.MapFrom(src => src.ClientRequestDraftId));
    }
}