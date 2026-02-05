using System;

class Program
{
    static void Main()
    {
        // Сторонний (старый) логгер
        LegacyLogger legacyLogger = new LegacyLogger();

        // Адаптер, который приводит его к нужному интерфейсу
        ILogger logger = new LoggerAdapter(legacyLogger);

        // Клиентский код работает с ILogger
        logger.Log("info", "Application started");
        logger.Log("warning", "Low disk space");
        logger.Log("error", "Unexpected exception occurred");

        Console.ReadKey();
    }
}
