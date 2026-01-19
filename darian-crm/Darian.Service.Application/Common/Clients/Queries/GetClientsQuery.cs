using Darian.Service.Application.DTOs.Clients;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Clients.Queries;

public class GetClientsQuery(ClientsFilterModel filterModel) : IQuery<ClientGetDto>
{
    public ClientsFilterModel FilterModel { get; set; } = filterModel;
}