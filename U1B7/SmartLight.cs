using System;

public class SmartLight
{
    private bool _isNightMode = false;

    // Handles motion events
    public void HandleMotion(string location)
    {
        Console.WriteLine($"💡 Lights: Turning on lights in {location}");
        if (_isNightMode)
        {
            Console.WriteLine("    🌙 (dimmed to 30% — night mode)");
        }
    }

    // Handles time change events
    public void HandleTimeChange(string time)
    {
        if (time.Contains("PM") && !time.StartsWith("12"))
        {
            _isNightMode = true;
            Console.WriteLine("💡 Lights: Night mode activated");
        }
        else if (time.Contains("AM"))
        {
            _isNightMode = false;
            Console.WriteLine("💡 Lights: Day mode activated");
        }
    }
}