using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace static_构造函数_20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Commodity commodity1 = new Commodity("水杯",10);
            Commodity commodity2 = new Commodity("毛巾", 20);
            Commodity commodity3 = new Commodity("牙刷", 30);
            Commodity.ShowTotalStock();

        }
    }
}
