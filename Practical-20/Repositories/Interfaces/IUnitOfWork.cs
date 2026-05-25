namespace Practical_20.Repositories.Interfaces;

public interface IUnitOfWork
{
    IGenericRepository<Student> Students { get; }

    IGenericRepository<Log> Logs { get; }

    IGenericRepository<AuditLog> AuditLogs { get; }

    Task<int> SaveAsync(CancellationToken cancellationToken = default);
}
