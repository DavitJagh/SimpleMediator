namespace SimpleMediator.Domain.Abstraction;

public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
