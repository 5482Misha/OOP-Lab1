using System;
using System.Globalization;
using System.Text;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            double x = ReadDouble("Введіть значення x: ");
            double y = ReadDouble("Введіть значення y: ");
            double z = ReadDouble("Введіть значення z: ");

            double denominator = Math.Pow(x, 2) + Math.Pow(z, 3) + 4;

            if (Math.Abs(denominator) < 1e-12)
            {
                Console.WriteLine("\nПомилка обчислення: знаменник дорівнює нулю! Ділення на нуль неможливе.");
                Console.ResetColor();
            }
            else
            {
                double underRoot = 3 + Math.Tan(x) - (y / 2.0);
                double numerator = Math.Cbrt(underRoot);
                double s = numerator / denominator;

                if (double.IsNaN(s) || double.IsInfinity(s))
                {
                    Console.WriteLine("\nПомилка обчислення: порушення ОДЗ.");
                }
                else
                {
                    Console.WriteLine($"\nРезультат обчислення: s = {s:F4}");
                }
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу");
            Console.ReadKey();
        }

        static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    string normalized = input.Replace(',', '.');
                    if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                    {
                        return value;
                    }
                }

                Console.WriteLine("Помилка вводу! Введіть коректне число.");
            }
        }
    }
}