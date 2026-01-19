using Darian.Service.Application.DTOs.Specifications;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Specifications.Commands;

public class CreateSpecificationLineCommand(SpecificationLineCreateDto createDto) : ICommand<SpecificationLineCreateDto>
{
    public SpecificationLineCreateDto CreateDto = createDto;
}