public class LoggerAdapter : ILogger
{
    private readonly LegacyLogger _legacyLogger;

    public LoggerAdapter(LegacyLogger legacyLogger)
    {
        _legacyLogger = legacyLogger;
    }

    public void Log(string level, string message)
    {
        // Преобразуем формат
        string formattedMessage = $"{level.ToUpper()}: {message}";

        // Делегируем вызов старому логгеру
        _legacyLogger.WriteLog(formattedMessage);
    }
}
