using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 接口练习23
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car("宝马");
            car.Power = new OilPower();
            car.Run();
            ElectricBike electricBike = new ElectricBike("台铃");
            electricBike.Power = new ElectricPower();
            electricBike.Run();

        }
    }
}
