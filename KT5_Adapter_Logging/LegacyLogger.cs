using System;

public class LegacyLogger
{
    // Старый метод: логирует только одну строку
    public void WriteLog(string text)
    {
        Console.WriteLine($"[LEGACY LOG]: {text}");
    }
}
