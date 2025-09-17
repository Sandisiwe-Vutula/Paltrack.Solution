namespace Paltrack.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    IRepository<T> Repository<T>() where T : class;
    Task<int> SaveChangesAsync();
}

