using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Application.DTOs.Cars
{
    public class CarGetDto
    {
        public int Count { get; set; }
        public List<CarsGetLines> Cars { get; set; } = new();
    }

    public class CarsGetLines
    {
        public long Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public long WorkerId { get; set; }
        public string WorkerName { get; set; } = string.Empty;
        public int OdometerCurrent { get; set; }
        public DateTime Attorney { get; set; }
        public DateTime CreatedTime { get; set; }
    }
}
