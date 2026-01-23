using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Application.Filter
{
    public class ExpensesFilterModel : FilterPagination
    {
        public long? Id { get; set; }

        public string? Keyword { get; set; }

        public long? CarId { get; set; }

        public decimal? FromAmount { get; set; }
        public decimal? ToAmount { get; set; }

        public int? FromOdometer { get; set; }
        public int? ToOdometer { get; set; }

    }
}
