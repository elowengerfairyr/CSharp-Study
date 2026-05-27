using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 子调用父类构造函数11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car();
            car.TransportName = "特斯拉 Model 3";
            car.MaxSpeed = 250;
            car.ShowTransportInfo();


        }
    }
}
