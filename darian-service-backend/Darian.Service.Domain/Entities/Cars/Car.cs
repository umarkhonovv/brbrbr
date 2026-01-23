using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Assets;
using Darian.Service.Domain.Entities.Expenses;
using Darian.Service.Domain.Entities.Workers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Domain.Entities.Cars
{
    public class Car : AuditableEntity
    {
        public string Model { get; set; } = null!;

        public string Number { get; set; } = null!;

        public string Region { get; set; } = null!;

        public DateTime Attorney { get; set; }

        public int OdometerCurrent { get; set; }

        public int WorkerId { get; set; }
        public Worker? Worker { get; set; }

        public ICollection<Expense> Expenses { get; set; } = [];

    }
}
