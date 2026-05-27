using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 接口练习23
{
    internal class ElectricPower : IPower
    {
        public void ProvidePower()
        {
            Console.WriteLine("电车");
        }
    }
}
