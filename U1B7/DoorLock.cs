using System;
using System.Collections.Generic;

public class DoorLock
{
    private bool _isLocked = true;
    private List<string> _peopleHome = new List<string>();


    public void HandleArrival(string personName)
    {
        _peopleHome.Add(personName);
        _isLocked = false;

        Console.WriteLine($"🔓 DoorLock: Unlocked for {personName}");
        Console.WriteLine($"    People home: {_peopleHome.Count}");
    }


    public void HandleDeparture(string personName)
    {
        _peopleHome.Remove(personName);

        if (_peopleHome.Count == 0)
        {
            _isLocked = true;
            Console.WriteLine("🔒 DoorLock: All gone — door LOCKED");
        }
        else
        {
            Console.WriteLine($"🔓 DoorLock: {personName} left — {_peopleHome.Count} still home");
        }
    }
}