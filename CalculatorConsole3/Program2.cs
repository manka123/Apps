using System;

namespace Calculator
{
    public class Program
    {
        public static void Main()
        {
            Math calc = new Math();
            GUIConsoleApp arrayCalc = new GUIConsoleApp();

            while (true)
            {
                Console.WriteLine("\n0 - % от числа");
                Console.WriteLine("1 - *");
                Console.WriteLine("2 - /");
                Console.WriteLine("3 - -");
                Console.WriteLine("4 - +");
                Console.WriteLine("5 - Сумма");
                Console.WriteLine("6 - Поиск");
                Console.WriteLine("7 - Максимум");
                Console.WriteLine("8 - Минимум");
                Console.WriteLine("9 - Факториал");
                Console.WriteLine("10 - Целое и остаток");
                Console.WriteLine("11 - Доля, %");
                Console.WriteLine("12 - Сортировка");
                Console.WriteLine("13 - Размер");
                Console.WriteLine("-1 - Выход");
                Console.Write("Выбор: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                if (choice == -1)
                    break;
                else if ((choice >= 0 && choice <= 4) || choice == 11)
                {
                    Console.Write("a: ");
                    double a = Convert.ToDouble(Console.ReadLine());
                    Console.Write("b: ");
                    double b = Convert.ToDouble(Console.ReadLine());

                    if ((choice == 2 || choice == 11) && b == 0)
                        Console.WriteLine("Деление на 0!");
                    else if (choice == 0)
                        Console.WriteLine("Ответ: " + calc.Percent(a, b));
                    else if (choice == 1)
                        Console.WriteLine("Ответ: " + calc.Multiply(a, b));
                    else if (choice == 2)
                        Console.WriteLine("Ответ: " + calc.Divide(a, b));
                    else if (choice == 3)
                        Console.WriteLine("Ответ: " + calc.Subtract(a, b));
                    else if (choice == 4)
                        Console.WriteLine("Ответ: " + calc.Add(a, b));
                    else
                        Console.WriteLine("Ответ: " + calc.DPercent(a, b));
                }
                else if ((choice >= 5 && choice <= 8) || choice == 12 || choice == 13)
                {
                    Console.Write("Размер: ");
                    int size = Convert.ToInt32(Console.ReadLine());
                    if (size < 0)
                    {
                        Console.WriteLine("Неверный размер.");
                        continue;
                    }

                    int[] numbers = new int[size];
                    for (int i = 0; i < size; i++)
                    {
                        Console.Write("Число " + (i + 1) + ": ");
                        numbers[i] = Convert.ToInt32(Console.ReadLine());
                    }

                    if (choice == 5)
                        Console.WriteLine("Сумма: " + arrayCalc.Sum(numbers));
                    else if (choice == 6)
                    {
                        Console.Write("Найти: ");
                        int target = Convert.ToInt32(Console.ReadLine());
                        int index = arrayCalc.FindIndex(numbers, target);
                        if (index == -1)
                            Console.WriteLine("Не найден.");
                        else
                            Console.WriteLine("Индекс: " + index);
                    }
                    else if ((choice == 7 || choice == 8) && size == 0)
                        Console.WriteLine("Массив пуст.");
                    else if (choice == 7)
                        Console.WriteLine("Макс: " + arrayCalc.Max(numbers));
                    else if (choice == 8)
                        Console.WriteLine("Мин: " + arrayCalc.Min(numbers));
                    else if (choice == 12)
                    {
                        int[] sorted = arrayCalc.Sort(numbers);
                        Console.Write("Сортировка: ");
                        if (size == 0)
                            Console.Write("(пусто)");
                        for (int i = 0; i < size; i++)
                            Console.Write(sorted[i] + " ");
                        Console.WriteLine();
                    }
                    else
                        Console.WriteLine("Размер: " + arrayCalc.Count(numbers));
                }
                else if (choice == 9)
                {
                    Console.Write("n (0-20): ");
                    int n = Convert.ToInt32(Console.ReadLine());
                    if (n < 0 || n > 20)
                        Console.WriteLine("Число от 0 до 20.");
                    else
                        Console.WriteLine("n! = " + calc.Factorial(n));
                }
                else if (choice == 10)
                {
                    Console.Write("a (целое): ");
                    int a = Convert.ToInt32(Console.ReadLine());
                    Console.Write("b (целое): ");
                    int b = Convert.ToInt32(Console.ReadLine());
                    if (b == 0)
                        Console.WriteLine("Деление на 0!");
                    else
                    {
                        Console.WriteLine("Целое: " + calc.Div(a, b));
                        Console.WriteLine("Остаток: " + calc.Mod(a, b));
                    }
                }
                else
                    Console.WriteLine("Нет пункта.");
            }
        }
    }
}
