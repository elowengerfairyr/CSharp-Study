using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 方法重载17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CoffeeOrder coffeeOrder1 = new CoffeeOrder("拿铁", 6);
            coffeeOrder1.ShowOrderInfo(true);
            CoffeeOrder coffeeOrder2 = new CoffeeOrder("美式", 2);
            coffeeOrder2.ShowOrderInfo();
           
        }
    }
}
