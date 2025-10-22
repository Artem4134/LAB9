using System;

public delegate void TemperatureEventHandle(string message);
public delegate void MotionEventHandler(string message);

public class TemperatureSensor
{

    public event TemperatureEventHandle? OnOverheat;

    public void CheckTemperature(int currentTemp)
    {
        if (currentTemp > 30)
        {
            OnOverheat?.Invoke($"!! Температура критическая: {currentTemp}C!");
        }
    }
}


public class MotionSensor
{
    public event MotionEventHandler? OnMotionDetected;

    public void DetectMotion(bool isMotion)
    {
        if (isMotion)
        {
            OnMotionDetected?.Invoke("!! Обнаружено движение в коридоре!");
        }
    }
}

public class SmartLight
{
    private bool isOn = false;
    
    public void TurnOn(string message)
    {
        if (!isOn)
        {
            isOn = true;
            Console.WriteLine("[Лампочка]! Включена(триггер: движение)");

        }
    }

    public void TurnOff()
    {
        if (isOn)
        {
            isOn = false;
            Console.WriteLine("[Лампочка]! Выключена(прошло время без движения)");

        }
    }
}

public class Notifier
{
    public static void SendTemperatureAlert(string message)
    {
        Console.WriteLine($"Уведомление: {message}");
    }

    public static void LogMotionEvent(string message)
    {
        Console.WriteLine($"Лог: {message} (время: {DateTime.Now})");
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        var tempSensor = new TemperatureSensor();
        var motionSensor = new MotionSensor();
        var smartLight = new SmartLight();

        tempSensor.OnOverheat += Notifier.SendTemperatureAlert;
        motionSensor.OnMotionDetected += Notifier.LogMotionEvent;
        motionSensor.OnMotionDetected += smartLight.TurnOn;

        Console.WriteLine("=== Симуляция умного дома ===");
        motionSensor.DetectMotion(true);
        smartLight.TurnOn("Обнаружение движение");
        Thread.Sleep(3000);
        smartLight.TurnOff();

        Console.ReadLine(); 
    }
}






