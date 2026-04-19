// Program.cs
using Laba5;                    // Підключення нашої бібліотеки
using System;

namespace Laba5Test
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Варіант 14\n");

            // Створення об'єктів
            Row row = new Row("Привіт! Як справи?");
            Symbol symbol = new Symbol("К");
            Digit digit = new Digit('8');

            // Демонстрація поліморфізму
            Row[] objects = { row, symbol, digit };

            Console.WriteLine("=== Демонстрація поліморфізму та віртуальних функцій ===");
            foreach (var obj in objects)
            {
                Console.WriteLine(obj);
                Console.WriteLine($"Довжина (площа): {obj.GetLength()}");

                obj.Reduce();   // Виклик віртуального методу
                Console.WriteLine($"Після виклику Reduce(): {obj}");

                Console.WriteLine(new string('─', 65));
            }

            // Обчислення площі та периметру
            Console.WriteLine("\n=== Обчислення площі та периметру об'єктів ===");
            foreach (var obj in objects)
            {
                int length = obj.GetLength();
                Console.WriteLine($"{obj.GetType().Name,-12} | " +
                                  $"Площа = {length,3} | " +
                                  $"Периметр = {2 * length,4}");
            }

            Console.WriteLine("\nПрограма завершена успішно.");
            Console.ReadKey();
        }
    }
}