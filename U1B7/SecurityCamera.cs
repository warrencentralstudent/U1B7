using System;

public class SecurityCamera
{
    private int _clipCount = 0;

    // Handles motion detection
    public void HandleMotion(string location)
    {
        _clipCount++;
        Console.WriteLine($"📹 Camera: Recording clip #{_clipCount} at {location}");
    }

    // Handles alarm events
    public void HandleAlarm(string zone)
    {
        Console.WriteLine($"📹 Camera: 🚨 ALERT — Saving footage from {zone}");
        Console.WriteLine("📹 Camera: Sending alert to homeowner's phone");
    }
}