using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Application.DTOs.Cars
{
    public class CarUpdateDto
    {
        public long Id { get; set; }
        public string Model { get; set; } = null!;
        public string Number { get; set; } = null!;
        public string Region { get; set; } = null!;
        public int WorkerId { get; set; }
        public int OdometerCurrent { get; set; }
        public DateTime Attorney { get; set; }
    }
}
