using Darian.Service.Application.DTOs.Installments;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Installments.Commands;

public class UpdateInstallmentCommand(InstallmentUpdateDto dto) : ICommand<InstallmentUpdateDto>
{
    public InstallmentUpdateDto Dto { get; set; } = dto;
}
