using Darian.Service.Domain.Entities.Cars;
using Darian.Service.Domain.Entities.Expenses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Application.Common.Cars.Service
{
    public interface ICarsService
    {
        IQueryable<Car> Get(Expression<Func<Car, bool>>? predicate);

        Task<Car?> GetByIdAsync(int id, CancellationToken cancellationToken);

        Task<Car?> CreateAsync(Car car, CancellationToken cancellationToken);

        Task<Car?> UpdateAsync(Car car, CancellationToken cancellationToken);

        Task<bool> DeleteByIdAsync(long id, CancellationToken cancellationToken);
    }
}
