namespace Practical_20.Models;

public class Log : BaseEntity
{
    public string Level { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public string? StackTrace { get; set; }

}
