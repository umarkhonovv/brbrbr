using Darian.Service.Domain.Common.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Application.Common.Cars.Commands
{
    public class DeleteCarCommand(long id) : ICommand<bool>
    {
        public long Id { get; set; } = id;
    }
}
