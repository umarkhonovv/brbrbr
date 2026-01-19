using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.DTOs.Tasks;

public class TaskStatusUpdateDto
{
    public int Id { get; set; }

    public EDocStatus Status { get; set; }
}
