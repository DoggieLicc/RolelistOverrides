using System;

public class ModLogger
{
    public static void Log(object message)
    {
        Log(message.ToString());
    }

    public static void Log(string message)
    {
        Console.WriteLine($"[RolelistOverrides] {message}");
    }
}
