namespace Darian.Service.Application.DTOs.CashAccounts;

public class CashAccountUpdateDto
{
    public int Id { get; set; }

    public string AccountName { get; set; } = default!;

    public decimal Balance { get; set; }
}