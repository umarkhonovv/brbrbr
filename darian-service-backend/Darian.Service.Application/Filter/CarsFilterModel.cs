using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Application.Filter
{
    public class CarsFilterModel : FilterPagination
    {
        public long? Id { get; set; }

        public string? Keyword { get; set; }

        public string? Model { get; set; }

        public string? Number { get; set; }

        public string? Region { get; set; }

        public int? WorkerId { get; set; }
    }
}
