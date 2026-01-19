namespace Darian.Service.Domain.Identity;

public interface IUserContext
{
    int SystemId { get; set; }

    int? UserId { get; set; }

    int GetRequiredUserId();
}