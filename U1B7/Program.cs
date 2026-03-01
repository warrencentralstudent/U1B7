using System;

Console.WriteLine("╔══════════════════════════════════════╗");
Console.WriteLine("║     🏠 Smart Home Simulator          ║");
Console.WriteLine("╚══════════════════════════════════════╝");
Console.WriteLine();

// Step 1: Create the HomeHub
var hub = new HomeHub();

// Step 2: Create devices
var thermostat = new Thermostat();
var lights = new SmartLight();
var camera = new SecurityCamera();
var doorLock = new DoorLock();
var speaker = new SmartSpeaker();

// Step 3: Subscribe devices to hub events

// Thermostat
hub.OnTemperatureChanged += thermostat.HandleTemperature;

// SmartLight
hub.OnMotionDetected += lights.HandleMotion;
hub.OnTimeChanged += lights.HandleTimeChange;

// SecurityCamera
hub.OnMotionDetected += camera.HandleMotion;
hub.OnAlarmTriggered += camera.HandleAlarm;

// DoorLock
hub.OnPersonArrived += doorLock.HandleArrival;
hub.OnPersonLeft += doorLock.HandleDeparture;

// SmartSpeaker (subscribes to everything)
hub.OnTemperatureChanged += speaker.AnnounceTemperature;
hub.OnMotionDetected += speaker.AnnounceMotion;
hub.OnAlarmTriggered += speaker.AnnounceAlarm;
hub.OnPersonArrived += speaker.AnnounceArrival;
hub.OnPersonLeft += speaker.AnnounceDeparture;


// Step 4: Simulate a day in the smart home!

Console.WriteLine("\n🌅 === MORNING ROUTINE ===");
hub.SimulateTemperatureChange(68);
hub.SimulateTimeChange("7:00 AM");
hub.SimulatePersonArrival("Dad");

Console.WriteLine("\n☀️ === MIDDAY ===");
hub.SimulateTemperatureChange(78);
hub.SimulateMotion("Backyard");

Console.WriteLine("\n🌙 === EVENING ===");
hub.SimulateTimeChange("9:00 PM");
hub.SimulatePersonArrival("Mom");
hub.SimulateMotion("Front Porch");

Console.WriteLine("\n🚨 === LATE NIGHT ===");
hub.SimulateTemperatureChange(35);
hub.SimulateAlarm("Back Door");
hub.SimulatePersonDeparture("Intruder");

Console.WriteLine("\n✅ Simulation Complete!");