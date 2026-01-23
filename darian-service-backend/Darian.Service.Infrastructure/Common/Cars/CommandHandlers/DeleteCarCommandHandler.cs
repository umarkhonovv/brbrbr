using Darian.Service.Application.Common.Cars.Commands;
using Darian.Service.Application.Common.Cars.Service;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Infrastructure.Common.Cars.CommandHandlers
{
    public class DeleteCarCommandHandler(ApplicationDbContext dbContext) : ICommandHandler<DeleteCarCommand, bool>
    {
        public async Task<bool> Handle(DeleteCarCommand request, CancellationToken cancellationToken)
        {
            var query = dbContext.Cars.Where(entity => entity.Id == request.Id);

            var car = await query.FirstOrDefaultAsync(cancellationToken)
                ?? throw new InvalidOperationException($"Vehicle does not exist with ID {request.Id}");

            var hasConnection = await query.AnyAsync(entity =>
                entity.WorkerId != 0,
                cancellationToken);

            if (hasConnection)
                throw new InvalidOperationException($"Vehicle has relation with other tables with ID '{request.Id}'.");

            dbContext.Cars.Remove(car);

            await dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}

