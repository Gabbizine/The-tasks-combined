using System;

namespace CM2115_SmartHome.devices.Thermo;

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

public interface ITimer
{
    void SetTimer(int minutes);
    void CancelTimer();
}

public interface IThermostat : ISenseTemp, ITargetTemp, ITimer
{
    void AdjustTemperature();
}
public class Thermostat : Device
{
    private string status;
    private double currentTemperature;
    private double targetTemperature;

    private int timer; // in minutes
    public int Timer { get { return timer; } }      
    public Thermostat() : base()
    {
        this.currentTemperature = 20.0; // Default current temperature
        this.targetTemperature = 22.0; // Default target temperature
        this.status = "Idle";
        this.timer = 0;
    }

    public void SetTimer(int minutes)
    {
        // Implementation for setting a timer (if needed)
        Console.WriteLine($"Timer set for {minutes} minutes.");
        this.timer = minutes;

        if (minutes > 0)
        {
            Console.WriteLine($"Thermostat will adjust temperature in {minutes} minutes.");
        }
        else
        {
            Console.WriteLine("Timer cancelled.");
        }
    }

    public void AdjustTemperature()
    {
        if (currentTemperature < targetTemperature)
        {
            status = "Heating";
            Console.WriteLine("Thermostat is heating to reach the target temperature.");
        }
        else if (currentTemperature > targetTemperature)
        {
            status = "Cooling";
            Console.WriteLine("Thermostat is cooling to reach the target temperature.");
        }
        else
        {
            status = "Idle";
            Console.WriteLine("Thermostat is idle. Target temperature reached.");
        }

        // Use the timer value to avoid the warning
        Console.WriteLine($"Timer is currently set to {SetTimer} minutes.");
    }
    public void SetTemperature(double temperature)
    {
        currentTemperature = temperature;
        Console.WriteLine($"Current temperature set to {currentTemperature}°C.");
        return;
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