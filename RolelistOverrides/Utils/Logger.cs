using UnityEngine;

public class ModLogger
{
    public static void Log(object message)
    {
        Log(message.ToString());
    }

    public static void Log(string message)
    {
        Debug.Log($"[RolelistOverrides] {message}");
    }
}
