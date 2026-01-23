using Darian.Service.Application.DTOs.Cars;
using Darian.Service.Domain.Common.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Application.Common.Cars.Commands
{
    public class UpdateCarCommand(CarUpdateDto carUpdateDto) : ICommand<bool>
    {
        public CarUpdateDto CarUpdateDto { get; set; } = carUpdateDto;
    }
}
