using Darian.Service.Application.DTOs.Users;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Users.Queries;

public class GetUsersQuery(UsersFilterModel filterModel) : IQuery<List<UserGetDto>>
{
    public UsersFilterModel FilterModel { get; set; } = filterModel;
}