using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 子调用父的构造函数12
{
    internal class OfficeSupplies
    {

        public string Name { get; set; }
        public double Price { get; set; }

        public OfficeSupplies()
        {
            
        }
        public OfficeSupplies(string name, double price)
        {
            Name=name;
            Price=price;
        }
        public void ShowSupplyInfo()
        {
            Console.WriteLine($"用品名称：{Name}，单价：{Price} 元");
        }
    }
}
