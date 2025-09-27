using System;
using CM2115_SmartHome.devices.Lp;
using CM2115_SmartHome.devices.Lc;
using CM2115_SmartHome.devices.Ls;
using CM2115_SmartHome.devices.Md;
using CM2115_SmartHome.devices.Thermo;
using CM2115_SmartHome.devices.Plug;
using CM2115_SmartHome.devices.L;

namespace CM2115_SmartHome.devices;

public abstract class Device
{
 public string Status
 {
     get => _status;
 }
//Debugging prevents null
 

protected string _status;//extra debugger
public Device()
{
    this._status = "Unknown";//another debugger
}
}

public interface IPrint{ //declaring the interfaces
    void Print(String text);
}

public interface ICopy
{
    void Copy(String text);
}


public interface IScan
{
    void Scan(String text);
}

public interface IFax : IPrint, IScan//combining the interfaces
{
    void Fax(string text);
}
public class MultiFunctionDevice : ICopy, IScan, IFax//nested interfaces

{
    public void Copy(string text)//execute code behind the scenes 
    {
        Console.WriteLine("Copying:" + text + " on multi-function device");
    }

    public void Scan(string text)
    {
        Console.WriteLine("Scanning:" + text + " on multi-function device");
    }

    public void Print(string text)
    {
        Console.WriteLine("Printing:" + text + " on multi-function device");
    }

    public void Fax(string text)
    {
        Console.WriteLine("Faxing: " + text + " on multi-function device");
    }
}

public interface IBrightness
{
    void SetBrightness(int level);
    int GetBrightness();
}
public interface IRemote
{
    void ConnectRemote(string remoteId);
    void DisconnectRemote();
}

public interface ISwitchable
{
    void TurnOn();
    void TurnOff();
}

public interface ITimer
{
    void SetTimer(int minutes);
    void CancelTimer();
}

public interface IEnergyMonitor
{
    double GetEnergyUsage();
}

public interface IPlug : ISwitchable, ITimer, IEnergyMonitor
{
    void Plug();
}
public class SmartPlug : Device, ISwitchable, ITimer, IEnergyMonitor
{
    private bool isOn;
    private double energyUsage; // in kWh
    private int timer; // in minutes

    public SmartPlug() : base()
    {
        this.isOn = false;
        this.energyUsage = 0.0;
        this.timer = 0;
        this._status = "Off";
    }

    public void TurnOn()
    {
        if (!isOn)
        {
            isOn = true;
            _status = "On";
            Console.WriteLine("SmartPlug is now ON.");
        }
    }

    public void TurnOff()
    {
        if (isOn)
        {
            isOn = false;
            _status = "Off";
            Console.WriteLine("SmartPlug is now OFF.");
        }
    }

    public void SetTimer(int minutes)
    {
        if (minutes > 0)
        {
            timer = minutes;
            Console.WriteLine($"Timer set for {minutes} minutes.");
        }
    }

    public void CancelTimer()
    {
        timer = 0;
        Console.WriteLine("Timer cancelled.");
    }

    public double GetEnergyUsage()
    {
        // Simulate energy usage calculation
        energyUsage += isOn ? 0.1 : 0.0; // Increment by 0.1 kWh if on
        return energyUsage;
    }


}
public interface ISenseTemp
{
    void SetTemperature(double temperature);
    double GetCurrentTemperature();
}

public interface ITargetTemp
{
    void SetTargetTemperature(double temperature);
    double GetTargetTemperature();

}

public interface IThermostat : ISenseTemp, ITargetTemp, ITimer
{
    void AdjustTemperature();
}

public class Thermostat : Device
{

    private double currentTemperature;
    private double targetTemperature;

    private int timer; // in minutes

    public Thermostat() : base()
    {
        this.currentTemperature = 20.0; // Default current temperature
        this.targetTemperature = 22.0; // Default target temperature
        this._status = "Idle";
        this.timer = 0;
    }

    public void SetTimer(int minutes)
    {
        // Implementation for setting a timer (if needed)
        Console.WriteLine($"Timer set for {minutes} minutes.");
    }

    public void AdjustTemperature()
    {
        if (currentTemperature < targetTemperature)
        {
            _status = "Heating";
            Console.WriteLine("Thermostat is heating to reach the target temperature.");
        }
        else if (currentTemperature > targetTemperature)
        {
            _status = "Cooling";
            Console.WriteLine("Thermostat is cooling to reach the target temperature.");
        }
        else
        {
            _status = "Idle";
            Console.WriteLine("Thermostat is idle. Target temperature reached.");
        }
    }
    public void SetTemperature(double temperature)
    {
        currentTemperature = temperature;
        Console.WriteLine($"Current temperature set to {currentTemperature}°C.");
    }

    public double GetCurrentTemperature()
    {
        return currentTemperature;
    }

    public void SetTargetTemperature(double temperature)
    {
        targetTemperature = temperature;
        Console.WriteLine($"Target temperature set to {targetTemperature}°C.");
    }

    public double GetTargetTemperature()
    {
        return targetTemperature;
    }


}

public class Light : Device, ISwitchable, IBrightness, IRemote
{
    private bool isOn;
    private int brightness; // Brightness level from 0 to 100
    private string? connectedRemoteId;

    public Light() : base()
    {
        this.isOn = false;
        this.brightness = 0;
        this.connectedRemoteId = null;
        this._status = "Off";
    }

    public void TurnOn()
    {
        if (!isOn)
        {
            isOn = true;
            _status = "On";
            brightness = 100; // Default brightness when turned on
            Console.WriteLine("Light is now ON.");
        }
    }

    public void TurnOff()
    {
        if (isOn)
        {
            isOn = false;
            _status = "Off";
            brightness = 0;
            Console.WriteLine("Light is now OFF.");
        }
    }

    public void SetBrightness(int level)
    {
        if (level < 0 || level > 100)
        {
            Console.WriteLine("Brightness level must be between 0 and 100.");
            return;
        }
        brightness = level;
        if (isOn)
        {
            Console.WriteLine($"Light brightness set to {brightness}%.");
        }
        else
        {
            Console.WriteLine("Light is off. Turn it on to see the brightness change.");
        }
    }

    public int GetBrightness()
    {
        return brightness;
    }

    public void ConnectRemote(string remoteId)
    {
        connectedRemoteId = remoteId;
        Console.WriteLine($"Remote {remoteId} connected to the light.");
    }

    public void DisconnectRemote()
    {
        if (connectedRemoteId != null)
        {
            Console.WriteLine($"Remote {connectedRemoteId} disconnected from the light.");
            connectedRemoteId = null;
        }
        else
        {
            Console.WriteLine("No remote is currently connected.");
        }
    }

    public interface ThermoPlug : IThermostat, IPlug
    {
        void DisplayStatus();
    }

    public interface LightPlug : ISwitchable, ITimer, IEnergyMonitor, IBrightness
    {
        void DisplayStatus();
    }
}   


public class LaserPrinter : Device, IPrint  //inherits from abtract class and interface
{
    public void Print(string text)
    {
        Console.WriteLine("Printing: " + text + " on laser printer");
    }
}



class Program
{
    static void Main(string[] args)
    {
        MultiPlug(new MultiFunctionDevice(), new SmartPlug());//turns on the multi functioning device
        LaserLight(new SmartPlug(), new LaserPrinter(), new Light());//turns on printer laser
        SendToPrinter(new LaserPrinter(), "Hello world"); //prints command
        MultiFan(new Thermostat(), new SmartPlug(), new Light());// the fan that cools down the ultifunction device
        // the multi function device requires a fan as there are so many functions to this device that it overheats
        SendToPrinter(new MultiFunctionDevice(), "Hello world");//the multi function device produces the command
        
    }
    
    static void MultiPlug(MultiFunctionDevice mfd, SmartPlug plug)
    {
        mfd.Print("Document1");
        mfd.Scan("Document2");
        mfd.Copy("Document3");
        mfd.Fax("Document4");

        plug.TurnOn();
        plug.SetTimer(60);
        Console.WriteLine($"Energy usage: {plug.GetEnergyUsage()} kWh");
    }
    static void MultiFan(Thermostat thermo, SmartPlug plug, Light light)
    {
        thermo.SetTargetTemperature(24.0);
        thermo.SetTemperature(20.0);
        thermo.AdjustTemperature();
        thermo.SetTimer(15);

        plug.TurnOn();
        plug.SetTimer(45);
        Console.WriteLine($"Energy usage: {plug.GetEnergyUsage()} kWh");

        light.TurnOn();
        light.SetBrightness(50);
        light.ConnectRemote("Remote456");
        Console.WriteLine($"Light brightness: {light.GetBrightness()}%");
    }

    static void LaserLight(SmartPlug plug, LaserPrinter printer, Light light)
    {
        plug.TurnOn();
        plug.SetTimer(30);
        Console.WriteLine($"Energy usage: {plug.GetEnergyUsage()} kWh");

        light.TurnOn();
        light.SetBrightness(75);
        light.ConnectRemote("Remote123");
        Console.WriteLine($"Light brightness: {light.GetBrightness()}%");

        printer.Print("Test Page");
    }


    static void SendToPrinter(IPrint printer, string text)//final step to printing
    {
        printer.Print(text);
    }
}
