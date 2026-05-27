using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 接口练习23
{
    internal class ElectricBike : Vehicle
    {
        public IPower Power;
        public ElectricBike(string name) : base(name)
        {
        }

        public override void Run()
        {
            Console.WriteLine(Name + "自行车");
            Power.ProvidePower();
        }
    }
}
