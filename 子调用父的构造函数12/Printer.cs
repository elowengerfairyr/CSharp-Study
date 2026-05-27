using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 子调用父的构造函数12
{
    internal class Printer: OfficeSupplies
    {
        public string PrintType { get; set; }
        public Printer()
        {
            
        }

        public Printer(string name, double price,string printType) : base(name, price)
        {
            PrintType = printType;
        }

       
    }
}
