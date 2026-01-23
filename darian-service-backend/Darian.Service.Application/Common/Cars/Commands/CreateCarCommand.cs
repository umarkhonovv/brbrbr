using Darian.Service.Application.DTOs.Cars;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Cars;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Application.Common.Cars.Commands
{
    public class CreateCarCommand(CarCreateDto carCreateDto) : ICommand<Car>
    {
        public CarCreateDto CarCreateDto { get; set; } = carCreateDto;
    }
}
