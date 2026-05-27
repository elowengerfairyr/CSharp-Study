using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 子调用父的构造函数12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Printer printer = new Printer("惠普 M281fdw", 1999, "彩色");
            printer.ShowSupplyInfo();
        }
    }
}
