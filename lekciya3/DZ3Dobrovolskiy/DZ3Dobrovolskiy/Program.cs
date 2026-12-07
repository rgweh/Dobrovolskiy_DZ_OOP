using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ3Dobrovolskiy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string error = "";

            while (true)
            {
                Console.Clear();
                Console.WriteLine(error);

                Console.WriteLine("1. DIV");
                Console.WriteLine("2. MOD");
                Console.WriteLine("3. НОД");
                Console.WriteLine("4. НОК");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите операцию: ");

                ICalculateble operation;
                switch (Console.ReadLine())
                {
                    case "1":
                        operation = new DIV();
                        break;
                    case "2":
                        operation = new MOD();
                        break;
                    case "3":
                        operation = new GCD();
                        break;
                    case "4":
                        operation = new LCM();
                        break;
                    case "0":
                    case null:
                        return;
                    default:
                        error = "Выберите пункт от 0 до 4";
                        continue;
                }

                error = "";

                if (!TryReadNumber("Введите первое число: ", out int a) ||
                    !TryReadNumber("Введите второе число: ", out int b))
                {
                    error = "Вводите только числа";
                    return;
                }

                try
                {
                    Console.WriteLine($"Результат: {operation.Calculate(a, b)}");
                }
                catch (DivideByZeroException)
                {
                    error = "Делить на ноль нельзя";
                    return;
                }
                catch (OverflowException)
                {
                    error = "Что-то пошло не так(((";
                    return;
                }

                Console.WriteLine("\nЛюбая клавиша для продолжения");
                Console.ReadKey();
            }
        }

        private static bool TryReadNumber(string prompt, out int number)
        {
            number = 0;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (input == null)
                {
                    return false;
                }

                if (int.TryParse(input, out number))
                {
                    return true;
                }

                Console.WriteLine("Введите целое число в диапазоне int.");
            }
        }
    }

    public interface ICalculateble
    {
        int Calculate(int a, int b);
    }

    public class DIV : ICalculateble
    {
        public int Calculate(int a, int b) => a / b;
    }

    public class MOD : ICalculateble
    {
        public int Calculate(int a, int b) => a % b;
    }
    public class GCD : ICalculateble
    {
        public int Calculate(int a, int b)
        {
            return checked((int)CalculateMagnitude(a, b));
        }

        internal static int CalculateMagnitude(int a, int b)
        {
            int first = Math.Abs((int)a);
            int second = Math.Abs((int)b);

            while (second != 0)
            {
                int remainder = first % second;
                first = second;
                second = remainder;
            }

            return first;
        }
    }
    public class LCM : ICalculateble
    {
        public int Calculate(int a, int b)
        {
            if (a == 0 || b == 0)
            {
                return 0;
            }

            int gcd = GCD.CalculateMagnitude(a, b);
            int lcm = Math.Abs(a / gcd * b);
            return checked((int)lcm);
        }
    }
}
