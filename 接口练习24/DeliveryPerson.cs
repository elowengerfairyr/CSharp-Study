using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 接口练习24
{
    internal abstract class DeliveryPerson
    {
        public IDeliveryTool DeliveryTool;
        public string Name { get; set; }
        public DeliveryPerson()
        {
        }
        public DeliveryPerson(string name)
        {
            Name = name;
        }
        public abstract void TakeOrder();
        public void StartDelivery()
        {
            TakeOrder();
            DeliveryTool.Move();
        }
    }
}
