using System;
using System.Collections.Generic;

namespace CalculatorLab
{
    class Program
    {
        static List<string> operationsHistory = new List<string>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool continueCalculations = true;

            Console.WriteLine("=== КАЛЬКУЛЯТОР ===");

            while (continueCalculations)
            {
                try
                {
                    
                    Console.Write("\nВведите первое число: ");
                    int number1 = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Введите второе число: ");
                    int number2 = Convert.ToInt32(Console.ReadLine());

                   
                    ShowMenu();

                   
                    Console.Write("Ваш выбор: ");
                    int choice = Convert.ToInt32(Console.ReadLine());

                    
                    switch (choice)
                    {
                        case 1:
                            PerformAddition(number1, number2);
                            break;
                        case 2:
                            PerformSubtraction(number1, number2);
                            break;
                        case 3:
                            PerformMultiplication(number1, number2);
                            break;
                        case 4:
                            PerformDivision(number1, number2);
                            break;
                        case 5:
                            continueCalculations = false;
                            Console.WriteLine("Выход из программы...");
                            break;
                        default:
                            Console.WriteLine("Ошибка! Неверный пункт меню.");
                            break;
                    }

                    
                    if (continueCalculations && operationsHistory.Count > 0)
                    {
                        ShowOperationsHistory();
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка! Введите корректное число.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Ошибка! Число слишком большое.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }

            Console.WriteLine("Программа завершена. Нажмите любую клавишу...");
            Console.ReadKey();
        }

        static void ShowMenu()
        {
            Console.WriteLine("\n=== ВЫБЕРИТЕ ОПЕРАЦИЮ ===");
            Console.WriteLine("1. Сложение");
            Console.WriteLine("2. Вычитание");
            Console.WriteLine("3. Умножение");
            Console.WriteLine("4. Деление");
            Console.WriteLine("5. Выход");
        }

        static void PerformAddition(int a, int b)
        {
            int result = a + b;
            string operation = $"{a} + {b} = {result}";
            Console.WriteLine($"Результат: {operation}");
            AddToHistory(operation);
        }

        static void PerformSubtraction(int a, int b)
        {
            int result = a - b;
            string operation = $"{a} - {b} = {result}";
            Console.WriteLine($"Результат: {operation}");
            AddToHistory(operation);
        }

        static void PerformMultiplication(int a, int b)
        {
            int result = a * b;
            string operation = $"{a} * {b} = {result}";
            Console.WriteLine($"Результат: {operation}");
            AddToHistory(operation);
        }
        static void PerformDivision(int a, int b)
        {
            if (b == 0)
            {
                Console.WriteLine("Ошибка! Деление на ноль невозможно.");
                return;
            }

            int result = a / b; 
            string operation = $"{a} / {b} = {result}";
            Console.WriteLine($"Результат: {operation}");
            AddToHistory(operation);
        }

        static void AddToHistory(string operation)
        {
            operationsHistory.Add(operation);

            
            if (operationsHistory.Count > 5)
            {
                operationsHistory.RemoveAt(0);
            }
        }

        static void ShowOperationsHistory()
        {
            Console.WriteLine("\n=== ИСТОРИЯ ОПЕРАЦИЙ ===");
            for (int i = 0; i < operationsHistory.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {operationsHistory[i]}");
            }
        }
    }
}