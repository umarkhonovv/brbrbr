using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Domain.Entities.Users;

public class UserStatus : Entity
{
    public string Name { get; set; } = null!;

    public ICollection<User> Users { get; set; } = new List<User>();
}