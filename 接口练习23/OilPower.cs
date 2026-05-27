using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 接口练习23
{
    internal class OilPower : IPower
    {
        public void ProvidePower()
        {
            Console.WriteLine("油车");
        }
    }
}
