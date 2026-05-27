using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 父类引用指向子类对象14
{
    internal class EBookReader : DigitalProduct
    {
        public string ScreenDpi {  get; set; }
        public override void BootUp()
        {
            Console.WriteLine("电子书阅读器开机，进入书架界面");
        }
        public EBookReader()
        {
            
        }

        public EBookReader(string productName, string storage, string screenDpi) : base(productName, storage)
        {
            ScreenDpi = screenDpi;
        }
    }
}
