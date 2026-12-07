using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEConsole
{
    public class ConsoleInput
    {
        public static int ReadInt(string prompt)
        {
            Console.Write(prompt);
            int result;
            while (!int.TryParse(Console.ReadLine(), out result))
            {
                Console.WriteLine("Введите целое число.");
                Console.Write(prompt);
            }
            return result;
        }

        public static string? ReadString(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine();
        }

        public static bool Confirm(string prompt = "Подтвердите действие")
        {
            while (true)
            {
                Console.Write($"{prompt} (y/n): ");
                var input = Console.ReadLine()?.Trim().ToLower();

                if (input == "y" || input == "yes" || input == "да" || input == "д")
                    return true;
                if (input == "n" || input == "no" || input == "нет" || input == "н")
                    return false;
                Console.WriteLine("Ошибка: введите y, n, да или нет.");
            }
        }
    }
}
