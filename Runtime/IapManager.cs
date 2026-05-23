using UnityEngine;

public class IapManager
{
    public static void Log(string eventName)
    {
        Debug.Log($"Iap Event: {eventName}");
    }
}