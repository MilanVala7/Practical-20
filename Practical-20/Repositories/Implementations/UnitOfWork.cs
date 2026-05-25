namespace Practical_20.Repositories.Implementations;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Students = new GenericRepository<Student>(_context);
        Logs = new GenericRepository<Log>(_context);
        AuditLogs = new GenericRepository<AuditLog>(_context);
    }

    public IGenericRepository<Student> Students { get; }

    public IGenericRepository<Log> Logs { get; }

    public IGenericRepository<AuditLog> AuditLogs { get; }

    public async Task<int> SaveAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
