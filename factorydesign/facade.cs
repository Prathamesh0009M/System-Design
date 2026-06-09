using System;

public class CPU
{
    public void Start()
    {
        Console.WriteLine("CPU started");
    }
}

public class Memory
{
    public void Load()
    {
        Console.WriteLine("Memory loaded");
    }
}

public class HardDrive
{
    public void Read()
    {
        Console.WriteLine("Reading OS files");
    }
}

public class Display
{
    public void TurnOn()
    {
        Console.WriteLine("Display turned on");
    }
}

// Facade
public class LaptopFacade
{
    private CPU cpu = new CPU();
    private Memory memory = new Memory();
    private HardDrive hardDrive = new HardDrive();
    private Display display = new Display();

    public void StartLaptop()
    {
        Console.WriteLine("Starting laptop...\n");

        cpu.Start();
        memory.Load();
        hardDrive.Read();
        display.TurnOn();

        Console.WriteLine("\nLaptop is ready to use.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        LaptopFacade laptop = new LaptopFacade();

        laptop.StartLaptop();

        Console.ReadLine();
    }
}