using EventService.Application.Common.Interfaces;

namespace EventService.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly EventDbContext _db;

    public UnitOfWork(EventDbContext db)
    {
        _db = db;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _db.SaveChangesAsync(cancellationToken);
    }
}
