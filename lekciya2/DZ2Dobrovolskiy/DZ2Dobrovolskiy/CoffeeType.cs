using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ2Dobrovolskiy
{
    internal class CoffeeType
    {
        public string NameType { get; }
        public int Price { get; }

        public CoffeeType(string nameType, int price)
        {
            NameType = nameType;
            Price = price;
        }

        public static CoffeeType[] GetBasicTypes()
        {
            return new[]
            {
                new CoffeeType("Латте", 129),
                new CoffeeType("Чёрный кофе", 69),
                new CoffeeType("Капучино", 109)
            };
        }

        public string Show => $"{NameType} {Price}р";
    }
}
