using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace params和out_18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double sum = OrderCalculator.CalcTotalAndAvg(out double average, 99.9, 59.9, 79.9);
            Console.WriteLine($"订单总价：{sum}，均价：{average}");
            double discountPrice = OrderCalculator.GetDiscountPrice(239.7, 0.9);
            Console.WriteLine($"折后价：{discountPrice}");
        }
    }
}
