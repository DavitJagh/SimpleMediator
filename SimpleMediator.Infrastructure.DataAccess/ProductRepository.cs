using SimpleMediator.Domain.Abstraction;
using SimpleMediator.Domain.Models;
using SimpleMediator.Infrastructure.DataAccess.Entities;

namespace SimpleMediator.Infrastructure.DataAccess;

public class ProductRepository : IProductRepository
{
    private readonly List<ProductEntity> _products = new();
    private int _nextId = 1;

    public Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IEnumerable<Product> result = _products.Select(p => new Product { Id = p.Id, Name = p.Name, Price = p.Price }).ToList();
        
        return Task.FromResult(result);
    }

    public Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        Product? result = null;
        var entity = _products.FirstOrDefault(p => p.Id == id);
        
        if (entity != null)
        {
            result = new Product { Id = entity.Id, Name = entity.Name, Price = entity.Price };
        }
        
        return Task.FromResult(result);
    }

    public Task<int> AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        var entity = new ProductEntity { Id = _nextId++, Name = product.Name, Price = product.Price };
        _products.Add(entity);
        int newId = entity.Id;
        
        return Task.FromResult(newId);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Simulated EF Core SaveChanges call covering both repos if using DB Context
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        var existing = _products.FirstOrDefault(p => p.Id == product.Id);
        
        if (existing != null)
        {
            existing.Name = product.Name;
            existing.Price = product.Price;
        }
        
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = _products.FirstOrDefault(p => p.Id == id);
        
        if (existing != null)
        {
            _products.Remove(existing);
        }
        
        return Task.CompletedTask;
    }
}

