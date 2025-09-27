using System;
using CM2115_SmartHome.devices.Md;
namespace CM2115_SmartHome.devices.Plug;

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
public class SmartPlug : Device
{
    private bool isOn; //on off switch
    private double energyUsage; // in kWh
    private int timer; // in minutes
    private string status; // On/Off status

    public SmartPlug() : base()
    {
        this.isOn = false;
        this.energyUsage = 0.0;
        this.timer = 0;
        this.status = "Off";
    }

    public void TurnOn()
    {
        if (!isOn)
        {
            isOn = true;
            status = "On";
            Console.WriteLine("SmartPlug is now ON.");
        }
    }

    public void TurnOff()
    {
        if (isOn)
        {
            isOn = false;
            status = "Off";
            Console.WriteLine("SmartPlug is now OFF.");
        }
    }

    public void SetTimer(int minutes)
    {
        if (minutes > 0)
        {
            timer = minutes;
            Console.WriteLine($"Timer set for {minutes} minutes.");
            // In a real implementation, you would start a countdown here.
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
        energyUsage += isOn ? 0.1 : 0.0; // Increment by 0.1 kWh for simplicity
        return energyUsage;
    }
}
