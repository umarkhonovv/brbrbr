using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Application.DTOs.Expenses
{
    public class ExpenseUpdateDto
    {
        public long Id { get; set; }
        public decimal Amount { get; set; }
        public string? Comment { get; set; }
        public ICollection<ExpenseAssetUpdateDto> Assets { get; set; } = [];
    }
}
