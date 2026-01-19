using Darian.Service.Application.DTOs;
using Darian.Service.Application.DTOs.Specifications;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Specifications.Queries;

public class GetSpecificationLineQuery(SpecificationFilterModel filterModel) : IQuery<List<SpecificationGetDto>>
{
    public SpecificationFilterModel FilterModel = filterModel;
}