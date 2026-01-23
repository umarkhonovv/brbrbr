using Darian.Service.Application.Common.Cars.Service;
using Darian.Service.Domain.Entities.Cars;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Infrastructure.Common.Cars.Service
{
    public class CarsService(IEntityRepositoryBase<Car, ApplicationDbContext> repository, ApplicationDbContext applicationDbContext)
    : ICarsService
    {
        public IQueryable<Car> Get(Expression<Func<Car, bool>>? predicate)
        {
            return applicationDbContext.Cars
                .Include(x => x.Worker)
                .Where(predicate ?? (x => true));
        }

        public async Task<Car?> CreateAsync(Car car, CancellationToken cancellationToken)
        {
            return await repository.CreateAsync(car, cancellationToken: cancellationToken);
        }

        public async Task<Car?> UpdateAsync(Car car, CancellationToken cancellationToken)
        {
            return await repository.UpdateAsync(car, cancellationToken: cancellationToken);
        }

        public async Task<bool> DeleteByIdAsync(long id, CancellationToken cancellationToken)
        {
            return await repository.DeleteByIdAsync((int)id, cancellationToken: cancellationToken) is not null;
        }

        public async Task<Car?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await repository.GetByIdAsync(id, cancellationToken: cancellationToken);
        }
    }
}
