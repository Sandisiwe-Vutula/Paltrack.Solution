using Microsoft.EntityFrameworkCore.Storage;
using Paltrack.Core.Interfaces;
using Paltrack.Infrastructure.Data;

namespace Paltrack.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly PaltrackDbContext _context;
    private readonly Dictionary<Type, object> _repositories;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(PaltrackDbContext context)
    {
        _context = context;
        _repositories = new Dictionary<Type, object>();
        Users = new UserRepository(_context);
    }

    public IUserRepository Users { get; private set; }

    public IRepository<T> Repository<T>() where T : class
    {
        var type = typeof(T);
        if (!_repositories.ContainsKey(type))
        {
            _repositories[type] = new Repository<T>(_context);
        }
        return (IRepository<T>)_repositories[type];
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}

