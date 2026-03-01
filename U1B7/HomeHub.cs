
public class HomeHub
{

    public delegate void TemperatureHandler(double temperature);
    public delegate void MotionHandler(string location);
    public delegate void AlarmHandler(string zone);
    public delegate void PersonHandler(string personName);
    public delegate void TimeHandler(string currentTime);
    
    public event TemperatureHandler OnTemperatureChanged;
    public event MotionHandler OnMotionDetected;
    public event AlarmHandler OnAlarmTriggered;
    public event PersonHandler OnPersonArrived;
    public event PersonHandler OnPersonLeft;
    public event TimeHandler OnTimeChanged;


    public void SimulateTemperatureChange(double newTemp)
    {
        Console.WriteLine($"\n  🌡️ Temperature changed to {newTemp}°F");
        OnTemperatureChanged?.Invoke(newTemp);
    }

    public void SimulateMotion(string location)
    {
        Console.WriteLine($"\n  👀 Motion detected in: {location}");
        OnMotionDetected?.Invoke(location);
    }

    public void SimulateAlarm(string zone)
    {
        Console.WriteLine($"\n  🚨 ALARM triggered at: {zone}");
        OnAlarmTriggered?.Invoke(zone);
    }

    public void SimulatePersonArrival(string name)
    {
        Console.WriteLine($"\n  🚶 {name} arrived home");
        OnPersonArrived?.Invoke(name);
    }

    public void SimulatePersonDeparture(string name)
    {
        Console.WriteLine($"\n  🚶 {name} left home");
        OnPersonLeft?.Invoke(name);
    }

    public void SimulateTimeChange(string time)
    {
        Console.WriteLine($"\n  🕐 Time is now: {time}");
        OnTimeChanged?.Invoke(time);
    }
}