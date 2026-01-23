using Darian.Service.Application.DTOs.Cars;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Application.Common.Cars.Queries
{
    public class GetCarsQuery(CarsFilterModel filterModel) : IQuery<CarGetDto>
    {
        public CarsFilterModel FilterModel { get; set; } = filterModel;
    }
}
