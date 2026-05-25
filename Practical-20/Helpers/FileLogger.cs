namespace Practical_20.Helpers;

public static class FileLogger
{
    public static async Task WriteAsync(string message)
    {
        Directory.CreateDirectory("Logs");
        var path = Path.Combine("Logs", "log.txt");
        await File.AppendAllTextAsync(path, message + Environment.NewLine);
    }
}
