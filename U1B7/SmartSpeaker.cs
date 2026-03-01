using System;

public class SmartSpeaker
{
    // Handles temperature events
    public HomeHub.TemperatureHandler AnnounceTemperature =
        (temp) => Console.WriteLine($"🔊 Speaker: Temperature is now {temp}°F");

    // Handles motion events
    public HomeHub.MotionHandler AnnounceMotion =
        (location) => Console.WriteLine($"🔊 Speaker: Motion detected in {location}");

    // Handles alarm events
    public HomeHub.AlarmHandler AnnounceAlarm =
        (zone) => Console.WriteLine($"🔊 Speaker: ⚠️ SECURITY ALERT at {zone}! ⚠️");

    // Handles person arrival events
    public HomeHub.PersonHandler AnnounceArrival =
        (name) => Console.WriteLine($"🔊 Speaker: Welcome home, {name}!");

    // Handles person departure events
    public HomeHub.PersonHandler AnnounceDeparture =
        (name) => Console.WriteLine($"🔊 Speaker: Goodbye, {name}! Stay safe!");
}