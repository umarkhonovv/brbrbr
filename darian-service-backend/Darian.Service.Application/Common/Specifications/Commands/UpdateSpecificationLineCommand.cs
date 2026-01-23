using Darian.Service.Application.DTOs.Specifications;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Specifications.Commands;

public class UpdateSpecificationLineCommand(SpecificationLineUpdateDto updateDto) : ICommand<SpecificationLineUpdateDto>
{
    public SpecificationLineUpdateDto UpdateDto = updateDto;
}