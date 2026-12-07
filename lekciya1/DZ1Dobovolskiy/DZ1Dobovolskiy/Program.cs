using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ1Dobovolskiy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Catalog catalog = new Catalog(15);


            while (true)
            {
                if (!Console.IsOutputRedirected)
                {
                    Console.Clear();
                }
                catalog.Print();

                Console.WriteLine();
                Console.WriteLine("1. По цене (сначала дорогие)");
                Console.WriteLine("2. По году поступления в гараж (сначала ранние)");
                Console.WriteLine("3. По году выпуска (сначала ранние)");
                Console.WriteLine("4. Сохранить в txt файл");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите пункт: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        catalog.SortByPrice();
                        break;
                    case "2":
                        catalog.SortByInGarageSince();
                        break;
                    case "3":
                        catalog.SortByYearRelease();
                        break;
                    case "4":
                        Saver.SaveToFile(catalog);
                        break;
                    case "0":
                    case null:
                        return;
                    default:
                        continue;
                }
            }
        }

        public static class Saver
        {
            public static void SaveToFile(Catalog cars)
            {
                using (var writer = new StreamWriter("save.txt"))
                {
                    writer.WriteLine($"{"Марка",-12} {"Владелец",-12} {"Год выпуска",-12} {"В гараже с",-12} {"Цена",-12}");

                    foreach (Car car in cars.Cars)
                    {
                        writer.WriteLine($"{car.Brand,-12} {car.OwnerName,-12} {car.YearRelease,-12} {car.InGarageSince,-12} {car.Price,-12}");
                    }
                }
            }
        }

        public class Catalog
        {
            public readonly Car[] Cars;

            public Catalog(int amount)
            {
                Cars = new Car[amount];

                for (int i = 0; i < amount; i++)
                {
                    Cars[i] = new Car();
                }
            }

            public void SortByPrice()
            {
                for (int i = 0; i < Cars.Length - 1; i++)
                {
                    int maxIndex = i;
                    for (int j = i + 1; j < Cars.Length; j++)
                    {
                        if (Cars[j].Price > Cars[maxIndex].Price)
                        {
                            maxIndex = j;
                        }
                    }

                    Car temp = Cars[i];
                    Cars[i] = Cars[maxIndex];
                    Cars[maxIndex] = temp;
                }
            }

            public void SortByInGarageSince()
            {
                for (int i = 0; i < Cars.Length - 1; i++)
                {
                    int minIndex = i;
                    for (int j = i + 1; j < Cars.Length; j++)
                    {
                        if (Cars[j].InGarageSince < Cars[minIndex].InGarageSince)
                        {
                            minIndex = j;
                        }
                    }

                    Car temp = Cars[i];
                    Cars[i] = Cars[minIndex];
                    Cars[minIndex] = temp;
                }
            }

            public void SortByYearRelease()
            {
                for (int i = 0; i < Cars.Length - 1; i++)
                {
                    int minIndex = i;
                    for (int j = i + 1; j < Cars.Length; j++)
                    {
                        if (Cars[j].YearRelease < Cars[minIndex].YearRelease)
                        {
                            minIndex = j;
                        }
                    }

                    Car temp = Cars[i];
                    Cars[i] = Cars[minIndex];
                    Cars[minIndex] = temp;
                }
            }

            public void Print()
            {
                Console.WriteLine();
                Console.WriteLine($"{"Марка",-12} {"Владелец",-12} {"Год выпуска",-12} {"В гараже с",-12} {"Цена",-12}");

                foreach (Car car in Cars)
                {
                    Console.WriteLine($"{car.Brand,-12} {car.OwnerName,-12} {car.YearRelease,-12} {car.InGarageSince,-12} {car.Price,-12}");
                }
            }


        }


        public class Car
        {
            private static Random RAND = new Random();
            private static int MIN_YEAR = 1995;
            private static int MAX_YEAR = 2025;
            private static int MIN_PRICE = 100000;
            private static int MAX_PRICE = 10000000;

            public string Brand { get; private set; }
            public string OwnerName { get; private set; }
            public int YearRelease { get; private set; }
            public int InGarageSince { get; private set; }
            public int Price { get; private set; }
            public Car()
            {
                var brands = (CarBrands[])Enum.GetValues(typeof(CarBrands));
                var names = (Names[])Enum.GetValues(typeof(Names));

                Brand = brands[RAND.Next(brands.Length)].ToString();
                OwnerName = names[RAND.Next(names.Length)].ToString();
                YearRelease = RAND.Next(MIN_YEAR, MAX_YEAR + 1);
                InGarageSince = RAND.Next(YearRelease, MAX_YEAR + 1);
                Price = RAND.Next(MIN_PRICE, MAX_PRICE + 1);
            }
        }

        public enum CarBrands
        {
            Toyota,
            Lada,
            UAZ,
            Lexus,
            Haval
        }

        public enum Names
        {
            Ivan,
            Dmitriy,
            Sergey,
            Luba,
            Grigoriy,
            Luka,
            Kevin
        }
    }
}
