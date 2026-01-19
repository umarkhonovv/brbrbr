using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Requests.Queries;

public class GetRequestsQuery(RequestsFilterModel filterModel) : IQuery<List<RequestGetDto>>
{
    public RequestsFilterModel FilterModel { get; set; } = filterModel;
}