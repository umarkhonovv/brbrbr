using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Application.DTOs.Expenses
{
    public class ExpenseGetDto
    {
        public int Count { get; set; }   
        public List<ExpensesGetLines> Expenses { get; set; } = [];
    }

    public class ExpensesGetLines
    {
        public long Id { get; set; }
        public decimal Amount { get; set; }
        public int Odometer { get; set; }
        public int PartsMileage { get; set; }
        public string? Comment { get; set; }
        public long CarId { get; set; }

        public string CarNumber { get; set; } = string.Empty;
        public DateTime CreatedTime { get; set; }
        public ICollection<ExpenseAssetGetDto> Assets { get; set; } = [];
    }
}
