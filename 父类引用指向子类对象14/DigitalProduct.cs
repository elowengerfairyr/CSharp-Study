using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 父类引用指向子类对象14
{
    internal abstract class DigitalProduct
    {
        public string ProductName {  get; set; }
        public string Storage { get; set; }
        public DigitalProduct()
        {
            
        }

        public DigitalProduct(string productName, string storage)
        {
            ProductName = productName;
            Storage = storage;
        }
        public abstract void BootUp();
        public virtual void ConnectNetwork()
        {
            Console.WriteLine("数码产品连接网络成功");
        }
        public void ShowProductInfo()
        {
            Console.WriteLine($"产品名称：{ProductName}，存储容量：{Storage}");
        }
    }
}
