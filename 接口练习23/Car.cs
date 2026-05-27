using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 接口练习23
{
    internal class Car : Vehicle
    {
        public IPower Power;
        public Car(string name) : base(name)
        {
        }

        public override void Run()
        {
            Console.WriteLine(Name + "汽车");
            Power.ProvidePower();
        }
    }
}
