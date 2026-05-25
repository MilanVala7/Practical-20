namespace Practical_20.Services.Interfaces;

public interface ILoggingService
{
    Task LogExceptionAsync(Exception ex);

    Task LogAuditAsync(string action, string entity);
}
