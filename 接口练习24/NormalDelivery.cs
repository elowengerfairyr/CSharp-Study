using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 接口练习24
{
    internal class NormalDelivery : DeliveryPerson
    {
        public NormalDelivery()
        {
            
        }

        public NormalDelivery(string name) : base(name)
        {
        }

        public override void TakeOrder()
        {
            Console.WriteLine(Name+"普通");
        }
    }
}
