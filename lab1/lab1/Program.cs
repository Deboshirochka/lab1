using System;

namespace CalculatorApp
{
    class Program
    {
        static double A = 0;
        static double B = 0;

        static void Main(string[] args)
        {
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("=== Калькулятор ===");
                Console.WriteLine($"A = {A}");
                Console.WriteLine($"B = {B}");
                Console.WriteLine();
                Console.WriteLine("1. Ввести А");
                Console.WriteLine("2. Ввести В");
                Console.WriteLine("3. Сложение (+)");
                Console.WriteLine("4. Вычитание (-)");
                Console.WriteLine("5. Умножение (*)");
                Console.WriteLine("6. Деление (/)");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите операцию: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введите значение A: ");
                        string inputA = Console.ReadLine();
                        if (double.TryParse(inputA, out double newA))
                        {
                            A = newA;
                            Console.WriteLine($"Значение A успешно установлено: {A}");
                        }
                        else
                        {
                            Console.WriteLine("Ошибка: введите корректное число!");
                        }
                        break;
                    case "2":
                        Console.Write("Введите значение B: ");
                        string inputB = Console.ReadLine();
                        inputB = inputB.Replace(',', '.');

                        if (double.TryParse(inputB, out double newB))
                        {
                            B = newB;
                            Console.WriteLine($"Установлено B = {B}");
                        }
                        else
                        {
                            Console.WriteLine("Ошибка: введите число!");
                            Console.WriteLine($"B осталось = {B}");
                        }
                        break;
                    case "3":
                        double result = A + B;
                        Console.WriteLine($"{A} + {B} = {result}");
                        break;
                    case "4":
                        Console.WriteLine($"{A} - {B} = {A - B}");
                        break;
                    case "5":
                        Console.WriteLine($"{A} * {B} = {A * B}");
                        break;
                    case "6":
                        if (B != 0)
                        {
                            Console.WriteLine($"{A} / {B} = {A / B}");
                        }
                        else
                        {
                            Console.WriteLine("Ошибка: деление на ноль!");
                        }
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("Нажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                }
            }
        }
    }
}