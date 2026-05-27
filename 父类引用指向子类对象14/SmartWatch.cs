using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 父类引用指向子类对象14
{
    internal class SmartWatch : DigitalProduct
    {
        public string WatchBrand {  get; set; }
        public SmartWatch()
        {
            
        }
        public SmartWatch(string productName, string storage,string watchBrand) : base(productName, storage)
        {
            WatchBrand = watchBrand;
        }

        public override void BootUp()
        {
            Console.WriteLine($"【{WatchBrand} 品牌】智能手表开机，显示健康数据");
        }
        public override void ConnectNetwork()
        {
            Console.WriteLine("智能手表通过蓝牙连接手机网络");
        }
    }
}
