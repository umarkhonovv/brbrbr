using Darian.Service.Application.DTOs.Installments;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Installments;

namespace Darian.Service.Application.Common.Installments.Commands;

public class CreateInstallmentCommand(InstallmentCreateDto dto) : ICommand<Installment>
{
    public InstallmentCreateDto Dto { get; set; } = dto;
}