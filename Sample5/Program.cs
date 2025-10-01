using System;
using System.Threading;
// Делегат для события TemperatureChanged
public delegate void TemperatureChangedEventHandler(object sender, TemperatureChangedEventArgs e);
// Класс TemperatureChangedEventArgs для передачи информации о температуре
public class TemperatureChangedEventArgs : EventArgs
{
    public double NewTemperature { get; }
    public TemperatureChangedEventArgs(double newTemperature)
    {
        NewTemperature = newTemperature;
    }
}
// Класс TemperatureSensor
public class TemperatureSensor
{
    private double currentTemperature;
    public event TemperatureChangedEventHandler TemperatureChanged;
    public double CurrentTemperature
    {
        get => currentTemperature;
        set
        {
            if (Math.Abs(currentTemperature - value) > 0.1) // Изменение более чем на 0.1 градуса
            {
                currentTemperature = value;
                OnTemperatureChanged(new TemperatureChangedEventArgs(currentTemperature));
            }
        }
    }
    protected virtual void OnTemperatureChanged(TemperatureChangedEventArgs e)
    {
        TemperatureChanged?.Invoke(this, e);
    }
    public void StartGeneratingTemperatures()
    {
        Random random = new Random();
        while (true)
        {
            // Генерация случайной температуры от 15 до 30 градусов
            double newTemperature = random.Next(15, 31) + random.NextDouble();
            CurrentTemperature = newTemperature;
            // Задержка на случайный промежуток от 1 до 10 секунд
            int delay = random.Next(1000, 10001);
            Thread.Sleep(delay);
        }
    }
}
// Класс Thermostat
public class Thermostat
{
    private double targetTemperature;
    public Thermostat(double targetTemperature)
    {
        this.targetTemperature = targetTemperature;
    }
    public void OnTemperatureChanged(object sender, TemperatureChangedEventArgs e)
    {
        Console.WriteLine($"Температура изменилась до {e.NewTemperature:F2}°C.");
        if (e.NewTemperature < targetTemperature)
        {
            Console.WriteLine("Включаем отопление.");
        }
        else
        {
            Console.WriteLine("Выключаем отопление.");
        }
    }
}
// Класс Program
class Program
{
    static void Main()
    {
        TemperatureSensor sensor = new TemperatureSensor();
        Thermostat thermostat = new Thermostat(22.0); // Целевая температура 22°C
        // Подписка на событие
        sensor.TemperatureChanged += thermostat.OnTemperatureChanged;
        // Запуск генерации температур в отдельном потоке
        Thread sensorThread = new Thread(sensor.StartGeneratingTemperatures);
        sensorThread.IsBackground = true; // Позволяет завершить программу, когда основной поток завершится
        sensorThread.Start();
        // Ожидание, чтобы программа не завершалась сразу
        Console.WriteLine("Нажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}
