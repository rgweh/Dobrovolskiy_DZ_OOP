using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace DZ2Dobrovolskiy
{
    public class CoffeeSize
    {
        public string NameSize { get; }
        public int Price { get; }

        public CoffeeSize(string nameType, int price)
        {
            NameSize = nameType;
            Price = price;
        }

        public static CoffeeSize[] GetBasicTypes()
        {
            return new[]
            {
                new CoffeeSize("Маленький", 0),
                new CoffeeSize("Средний", 39),
                new CoffeeSize("Большой", 69)
            };
        }

        public string Show => $"{NameSize} +{Price}р";
    }
}
