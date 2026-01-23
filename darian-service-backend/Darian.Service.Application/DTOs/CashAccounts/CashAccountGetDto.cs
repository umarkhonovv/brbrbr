using Darian.Service.Application.DTOs.Users;
using Darian.Service.Application.DTOs.Workers;

namespace Darian.Service.Application.DTOs.CashAccounts;

public class CashAccountGetDto
{
    public int Id { get; set; }

    public string AccountName { get; set; } = default!;
    public decimal Balance { get; set; }
    public decimal? ExpenseAmount { get; set; }

    public ICollection<UserGetDto> Users { get; set; } = [];
    public ICollection<WorkersGetLines> Workers { get; set; } = [];
}