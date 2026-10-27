using System;

namespace Calculator
{
    public class Program
    {
        public static void Main()
        {
            Console.Write("Операция (+, -, *, /): ");
            string operation = Console.ReadLine();

            Console.Write("Первое число: ");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Второе число: ");
            double b = Convert.ToDouble(Console.ReadLine());

            if (operation == "+")
            {
                Console.WriteLine("Результат: " + (a + b));
            }
            else if (operation == "-")
            {
                Console.WriteLine("Результат: " + (a - b));
            }
            else if (operation == "*")
            {
                Console.WriteLine("Результат: " + (a * b));
            }
            else if (operation == "/")
            {
                if (b == 0)
                {
                    Console.WriteLine("На ноль делить нельзя.");
                }
                else
                {
                    Console.WriteLine("Результат: " + (a / b));
                }
            }
            else
            {
                Console.WriteLine("Неизвестная операция.");
            }
        }
    }
}
