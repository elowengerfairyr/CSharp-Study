using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 接口练习24
{
    internal class Program
    {
        static void Main(string[] args)
        {
            NormalDelivery normalDelivery = new NormalDelivery("张三");
            Console.WriteLine(normalDelivery);
            normalDelivery.DeliveryTool = new CarTool();
            normalDelivery.StartDelivery();
        }
    }
}
