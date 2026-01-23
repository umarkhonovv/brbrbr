using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Assets;
using Darian.Service.Domain.Entities.Cars;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Domain.Entities.Expenses
{
    public class Expense : AuditableEntity
    {
        public decimal Amount { get; set; }
        public int Odometer { get; set; }
        public int PartsMileage { get; set; }
        public string? Comment { get; set; }

        public int CarId { get; set; }
        public Car? Car { get; set; }

        public ICollection<Asset> Assets { get; set; } = [];
    }
}
