using Darian.Service.Application.DTOs.Specifications;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Specifications;

namespace Darian.Service.Application.Common.Specifications.Commands;

public class CreateSpecificationCommand(SpecificationCreateDto createDto) : ICommand<Specification>
{
    public SpecificationCreateDto CreateDto { get; set; } = createDto;
}