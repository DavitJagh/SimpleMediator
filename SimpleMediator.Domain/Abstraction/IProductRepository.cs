using SimpleMediator.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SimpleMediator.Domain.Abstraction;

public interface IProductRepository : IUnitOfWork
{
    Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> AddAsync(Product product, CancellationToken cancellationToken = default);
    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}

