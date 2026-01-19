using AutoMapper;
using Darian.Service.Application.DTOs.Notification;
using Darian.Service.Domain.Entities.Notifications;

namespace Darian.Service.Infrastructure.Mappers.Notifications;

public class UserNotificationsMapper : Profile
{
    public UserNotificationsMapper()
    {
        CreateMap<UserNotification, UserNotificationDto>().ReverseMap();
    }
    
}