using System;

namespace CM2115_SmartHome.devices.L;


public interface ISwitchable
{
    void TurnOn();
    void TurnOff();
}

public interface IRemote
{
    void ConnectRemote(string remoteId);
    void DisconnectRemote();
    }

public interface IBrightness
{
    void SetBrightness(int level);
    int GetBrightness();
}

public class Light : Device, ISwitchable, IRemote, IBrightness
{
    private bool isOn;
    private int brightness; // Brightness level from 0 to 100
    private string? connectedRemoteId;
    private string status;

    public Light() : base()
    {
        this.isOn = false;
        this.brightness = 0;
        this.connectedRemoteId = null;
        this.status = "Off";
    }

    public void TurnOn()
    {
        if (!isOn)
        {
            isOn = true;
            status = "On";
            brightness = 100; // Default brightness when turned on
            Console.WriteLine("Light is now ON.");
        }
    }

    public void TurnOff()
    {
        if (isOn)
        {
            isOn = false;
            status = "Off";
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
        Console.WriteLine($"Remote {remoteId} connected to Light.");//$ for interpollated string
    }

    public void DisconnectRemote()
    {
        if (connectedRemoteId != null)
        {
            Console.WriteLine($"Remote {connectedRemoteId} disconnected from Light.");
            connectedRemoteId = null;
        }
        else
        {
            Console.WriteLine("No remote is currently connected to the Light.");
        }
    }
}
