using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Безопасное деление ===");
        
        try
        {
            Console.Write("Введите первое число: ");
            double firstNumber = Convert.ToDouble(Console.ReadLine());
            
            Console.Write("Введите второе число: ");
            double secondNumber = Convert.ToDouble(Console.ReadLine());
            
            if (secondNumber == 0)
            {
                throw new DivideByZeroException();
            }
            
            double result = firstNumber / secondNumber;
            Console.WriteLine($"Результат: {result}");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("На ноль делить нельзя!");
        }
        catch (FormatException)
        {
            Console.WriteLine("Ошибка: нужно ввести число!");
        }
        
        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}