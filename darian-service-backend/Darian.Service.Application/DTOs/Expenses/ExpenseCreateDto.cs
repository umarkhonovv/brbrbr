using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Application.DTOs.Expenses
{
    public class ExpenseCreateDto
    {
        public decimal Amount { get; set; }
        public int Odometer { get; set; }
        public int PartsMileage { get; set; }
        public string? Comment { get; set; }
        public long CarId { get; set; }
        public ICollection<ExpenseAssetCreateDto> Assets { get; set; } = [];
    }
}
