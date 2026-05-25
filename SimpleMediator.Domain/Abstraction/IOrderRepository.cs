using SimpleMediator.Domain.Models;

namespace SimpleMediator.Domain.Abstraction;

public interface IOrderRepository : IUnitOfWork
{
    Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(Order order, CancellationToken cancellationToken = default);
}
