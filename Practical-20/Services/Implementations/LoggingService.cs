namespace Practical_20.Services.Implementations;

public class LoggingService : ILoggingService
{
    private readonly IUnitOfWork _unitOfWork;

    public LoggingService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task LogExceptionAsync(Exception ex)
    {
        var entry = new Log
        {
            Level = "Error",
            Message = ex.Message,
            StackTrace = ex.StackTrace,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            await _unitOfWork.Logs.AddAsync(entry);
            await _unitOfWork.SaveAsync();
        }
        catch
        {
            await FileLogger.WriteAsync(ex.ToString());
        }
    }

    public async Task LogAuditAsync(string action, string entity)
    {
        var audit = new AuditLog
        {
            Action = action,
            EntityName = entity
        };

        await _unitOfWork.AuditLogs.AddAsync(audit);
        await _unitOfWork.SaveAsync();
    }
}
