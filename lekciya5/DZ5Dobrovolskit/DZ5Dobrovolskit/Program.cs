using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ5Dobrovolskit
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool working = true;
            int[] numbers = new int[5];
            int i = 0;
            Exception exc = null;

            while (working)
            {
                Console.Clear();

                ShowNumbers(numbers);
                if(exc != null)
                {
                    Console.WriteLine("Введеное число не добавлено из-за ошибки: \n" + exc.ToString());
                }


                Console.WriteLine("\n\nВведите число (массив поддерживает до 5 чисел)");
                int number;
                exc = ReadInput(out number);

                if (exc == null)
                {
                    try 
                    {
                        numbers[i] = number;
                        i++;
                    }
                    catch(Exception e)
                    {
                        exc = e;
                    }
                }
            }
        }

        static void ShowNumbers(int[] numbers)
        {
            foreach (int number in numbers)
            {
                Console.Write(number + " ");
            }


            Console.WriteLine("\n");
        }

        static Exception ReadInput(out int number)
        {
            string input = Console.ReadLine();
            Exception exc;

            try
            {
                number = Convert.ToInt32(input);
                exc = null;
            }
            catch (Exception e)
            {
                exc = e;
                number = 0;
            }

            return exc;
        }
    } 
}
