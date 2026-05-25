using SimpleMediator.Domain.Abstraction;
using SimpleMediator.Domain.Models;
using SimpleMediator.Infrastructure.DataAccess.Entities;

namespace SimpleMediator.Infrastructure.DataAccess;

public class OrderRepository : IOrderRepository
{
    private readonly List<OrderEntity> _orders = new();
    private int _nextId = 1;

    public Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = _orders.FirstOrDefault(o => o.Id == id);
        
        if (entity == null)
            return Task.FromResult<Order?>(null);

        var order = new Order 
        { 
            Id = entity.Id, 
            ProductId = entity.ProductId, 
            Quantity = entity.Quantity 
        };
        return Task.FromResult<Order?>(order);
    }

    public Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        var entity = new OrderEntity { Id = _nextId++, ProductId = order.ProductId, Quantity = order.Quantity };
        _orders.Add(entity);
        order.Id = entity.Id;
        
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Simulated EF Core SaveChanges
        return Task.CompletedTask;
    }
}
