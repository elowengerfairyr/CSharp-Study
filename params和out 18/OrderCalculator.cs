using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace params和out_18
{
    internal class OrderCalculator
    {
        public static double CalcTotalAndAvg(out double avg, params double[] prices)
        {
            if(prices.Length == 0)
            {
                avg = 0;
                return 0;
            }
            avg = prices.Average();
            return prices.Sum();
        }
        public static double GetDiscountPrice(double total, double discount)
        {
            return total * discount;
        }
    }
}
