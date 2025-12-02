using System;

class Program
{
    static void Main()
    {
        ComputingDevice device = new ComputingDevice();
        
        while (true)
        {
            try
            {
                Console.WriteLine("\nВычислительное устройство");
                Console.WriteLine("1. Ввести данные");
                Console.WriteLine("2. Показать данные");
                Console.WriteLine("3. Вычислить");
                Console.WriteLine("4. Выход");
                Console.Write("Выбор: ");
                
                string choice = Console.ReadLine();
                
                switch (choice)
                {
                    case "1":
                        device.Input();
                        break;
                    case "2":
                        device.Output();
                        break;
                    case "3":
                        device.CalculateArea();
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Нет такого варианта");
                        break;
                }
            }
            catch (Exception ex)
            {
                HandleError(ex);
            }
        }
    }
    
    static void HandleError(Exception ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }
}

class ComputingDevice
{
    private string name;
    private double width;
    private double height;
    
    public void Input()
    {
        Console.Write("Название: ");
        name = Console.ReadLine();
        
        if (String.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Название не может быть пустым");
        }
        
        Console.Write("Ширина: ");
        if (!Double.TryParse(Console.ReadLine(), out width) || width <= 0)
        {
            throw new ArgumentException("Ширина должна быть положительным числом");
        }
        
        Console.Write("Высота: ");
        if (!Double.TryParse(Console.ReadLine(), out height) || height <= 0)
        {
            throw new ArgumentException("Высота должна быть положительным числом");
        }
    }
    
    public void Output()
    {
        if (String.IsNullOrWhiteSpace(name))
        {
            throw new InvalidOperationException("Сначала введите данные");
        }
        
        Console.WriteLine($"\nУстройство: {name}");
        Console.WriteLine($"Ширина: {width}");
        Console.WriteLine($"Высота: {height}");
        Console.WriteLine($"Площадь: {GetArea()}");
    }
    
    public void CalculateArea()
    {
        if (String.IsNullOrWhiteSpace(name))
        {
            throw new InvalidOperationException("Сначала введите данные");
        }
        
        Console.WriteLine($"\nРасчет площади для {name}");
        Console.WriteLine($"Ширина: {width}, Высота: {height}");
        Console.WriteLine($"Площадь = {GetArea()}");
        
        Console.Write("\nВведите множитель: ");
        if (!Double.TryParse(Console.ReadLine(), out double multiplier) || multiplier <= 0)
        {
            throw new ArgumentException("Множитель должен быть положительным числом");
        }
        
        double scaledArea = GetArea() * multiplier;
        Console.WriteLine($"Масштабированная площадь: {scaledArea}");
    }
    
    private double GetArea()
    {
        return width * height;
    }
}
