using Darian.Service.Application.DTOs.Installments;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Installments.Queries;

public class GetInstallmentsQuery(InstallmentFilter filter) : IQuery<List<InstallmentGetDto>>
{
    public InstallmentFilter Filter { get; set; } = filter;
}