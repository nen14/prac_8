//**************************************
//* Практическая работа №8             *
//* Выполнил: Щур А.В.,группа 2-ИСПД   *
//* Задание:Практическая работа 8      *
//**************************************

using System;

namespace PR_8
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Введите количество посетителей спортзала: ");
                uint n = uint.Parse(Console.ReadLine());

                double total = 0;
                const double rate = 500;
                int i = 0;
                do
                {
                    Console.Write($"Часы для посетителя {i + 1}: ");
                    double hours = double.Parse(Console.ReadLine());
                    total += hours * rate;
                    i++;
                }
                while (i < n);

                Console.WriteLine($"\nОбщая сумма за день: {total} руб.");
                Console.ReadKey();
            }
            catch (FormatException fex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(fex.Message);
                Console.ResetColor();
            }
            catch (OverflowException oex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write(oex.Message);
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
                Console.ResetColor();
            }
        }
    }
}