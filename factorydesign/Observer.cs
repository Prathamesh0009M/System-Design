using System;
using System.Collections.Generic;

// Observer Interface
interface IObserver
{
    void Update(int temperature);
}

// Subject Interface
interface ISubject
{
    void Attach(IObserver observer);
    void Detach(IObserver observer);
    void Notify();
}

// Concrete Subject
class Machine : ISubject
{
    private List<IObserver> observers = new List<IObserver>();
    private int temperature;

    public int Temperature
    {
        get { return temperature; }
        set
        {
            temperature = value;
            Notify();
        }
    }

    public void Attach(IObserver observer)
    {
        observers.Add(observer);
    }

    public void Detach(IObserver observer)
    {
        observers.Remove(observer);
    }

    public void Notify()
    {
        foreach (var observer in observers)
        {
            observer.Update(temperature);
        }
    }
}

// Concrete Observer 1
class MaintenanceTeam : IObserver
{
    public void Update(int temperature)
    {
        if (temperature > 70)
        {
            Console.WriteLine(
                $"[Maintenance Team] Temperature is high: {temperature}°C. Schedule inspection.");
        }
    }
}

// Concrete Observer 2
class SafetyTeam : IObserver
{
    public void Update(int temperature)
    {
        if (temperature > 90)
        {
            Console.WriteLine(
                $"[Safety Team] DANGER! Temperature reached {temperature}°C.");
        }
    }
}

// Concrete Observer 3
class Dashboard
{
    public void Display(int temperature)
    {
        Console.WriteLine(
            $"[Dashboard] Current Machine Temperature: {temperature}°C");
    }
}

// Adapter Observer for Dashboard
class DashboardObserver : IObserver
{
    private Dashboard dashboard;

    public DashboardObserver(Dashboard dashboard)
    {
        this.dashboard = dashboard;
    }

    public void Update(int temperature)
    {
        dashboard.Display(temperature);
    }
}

// Main Program
class Program
{
    static void Main()
    {
        Machine machine = new Machine();

        MaintenanceTeam maintenance = new MaintenanceTeam();
        SafetyTeam safety = new SafetyTeam();
        Dashboard dashboard = new Dashboard();

        machine.Attach(maintenance);
        machine.Attach(safety);
        machine.Attach(new DashboardObserver(dashboard));

        Console.WriteLine("Machine Temperature = 60°C");
        machine.Temperature = 60;

        Console.WriteLine("\nMachine Temperature = 75°C");
        machine.Temperature = 75;

        Console.WriteLine("\nMachine Temperature = 95°C");
        machine.Temperature = 95;

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}