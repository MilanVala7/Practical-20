namespace Practical_20.Models;

public class AuditLog : BaseEntity
{
    public string EntityName { get; set; } = string.Empty;

    public int EntityId { get; set; }

    public string Action { get; set; } = string.Empty;

    public string Changes { get; set; } = string.Empty;

}
