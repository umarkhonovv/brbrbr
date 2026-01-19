using AutoMapper;
using Darian.Service.Application.DTOs.Tasks;
using Darian.Service.Domain.Entities.Tasks;
using Darian.Service.Domain.Enums;

namespace Darian.Service.Infrastructure.Mappers.Tasks;

public class TaskMapper : Profile
{
    public TaskMapper()
    {
        CreateMap<TaskCommentCreateDto, TaskComment>();
        CreateMap<TaskComment, TaskCommentGetDto>()
            .AfterMap((src, dest) =>
            {
                dest.FirstName = src.User?.FirstName!;
                dest.LastName = src.User?.LastName;
                dest.UserName = src.User?.UserName!;
                dest.PostTime = src.PostTime.ToOffset(TimeSpan.FromHours(5)).ToString("dd-MM-yyyy HH-mm-ss");
            });

        CreateMap<TaskCreateDto, TaskEntity>();
        CreateMap<TaskUpdateDto, TaskEntity>();


        CreateMap<TaskEntity, TaskGetDto>()
            .AfterMap((src, dest) =>
            {
                dest.AssignedToFirstName = src.AssignedTo?.FirstName!;
                dest.AssignedToLastName = src.AssignedTo?.LastName;
                dest.AssignedToUserName = src.AssignedTo?.UserName!;
                dest.AssignedToPhoneNumber = src.AssignedTo?.PhoneNumber!;
                dest.AssignedToRole = src.AssignedTo?.Role?.Name!;

                dest.CreatedByFirstName = src.CreatedBy?.FirstName!;
                dest.CreatedByLastName = src.CreatedBy?.LastName;
                dest.CreatedByUserName = src.CreatedBy?.PhoneNumber!;
                dest.CreatedByRole = src.CreatedBy?.Role?.Name!;

                dest.DeadlineAt = src.DeadlineAt.ToOffset(TimeSpan.FromHours(5)).ToString("dd-MM-yyyy HH-mm-ss");
                dest.NotifyAt = src.NotifyAt is not null
                    ? src.NotifyAt.Value.ToOffset(TimeSpan.FromHours(5)).ToString("dd-MM-yyyy HH-mm-ss")
                    : null;
                dest.CompletedAt = src.CompletedAt is not null
                    ? src.CompletedAt.Value.ToOffset(TimeSpan.FromHours(5)).ToString("dd-MM-yyyy HH-mm-ss")
                    : null;
                dest.ClosedAt = src.ClosedAt is not null
                    ? src.ClosedAt.Value.ToOffset(TimeSpan.FromHours(5)).ToString("dd-MM-yyyy HH-mm-ss")
                    : null;
                dest.PostAt = src.CreatedTime.ToOffset(TimeSpan.FromHours(5)).ToString("dd-MM-yyyy HH-mm-ss");

                dest.IsOverDue = src.Status == EDocStatus.Open && src.DeadlineAt < DateTimeOffset.UtcNow;
            });
    }
}
