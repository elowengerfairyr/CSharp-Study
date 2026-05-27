using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 接口练习24
{
    internal class VIPDelivery : DeliveryPerson
    {
        public VIPDelivery()
        {
            
        }

        public VIPDelivery(string name) : base(name)
        {
        }

        public override void TakeOrder()
        {
            Console.WriteLine(Name + "VIP");
        }
    }
}
