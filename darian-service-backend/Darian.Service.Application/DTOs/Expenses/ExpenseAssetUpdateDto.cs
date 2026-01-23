using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Application.DTOs.Expenses
{
    public class ExpenseAssetUpdateDto
    {
        public int Id { get; set; }

        public string Key { get; set; } = null!;
    }
}
