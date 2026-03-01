using System;

public class Thermostat
{
    private double _targetTemp = 72;

    // Handles temperature events
    public void HandleTemperature(double temperature)
    {
        if (temperature < 65)
        {
            Console.WriteLine($"Thermostat: Heating ON — raising to {_targetTemp}°F");
        }
        else if (temperature > 80)
        {
            Console.WriteLine($"Thermostat: AC ON — cooling to {_targetTemp}°F");
        }
        else
        {
            Console.WriteLine($"Thermostat: Comfortable at {temperature}°F");
        }
    }
}