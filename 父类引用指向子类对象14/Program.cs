using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 父类引用指向子类对象14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DigitalProduct[] products = new DigitalProduct[2];
            products[0] = new SmartWatch("Apple Watch Ultra2", "64GB", "苹果");
            products[1] = new EBookReader("Kindle Oasis", "32GB", "DPI300");
            foreach (DigitalProduct product in products)
            {
                //Console.WriteLine(product);
                //product.ShowProductInfo();
                //product.BootUp();
                //product.ConnectNetwork();
                if (product is SmartWatch)
                {
                    // 是智能手表，就可以安全访问子类独有属性 WatchBrand
                    SmartWatch watchs = (SmartWatch)product;
                    Console.WriteLine($"品牌：{watchs.WatchBrand}");
                }
                // 判断是不是 EBookReader
                else if (product is EBookReader)
                {
                    EBookReader readers = (EBookReader)product;
                    Console.WriteLine($"屏幕DPI：{readers.ScreenDpi}");
                }
                // as: 语法
                // 对象 as 子类类型
                // 用 as 安全转换
                // 转换失败不抛异常，返回 null 
                // 适合需要兼容旧代码的场景
                //SmartWatch watch = product as SmartWatch;
                //if (watch != null) // 必须判空！
                //{
                //    Console.WriteLine($"手表品牌：{watch.watchBrand}");
                //}

                //EBookReader reader = product as EBookReader;
                //if (reader != null)
                //{
                //    Console.WriteLine($"屏幕DPI：{reader.screenDpi}");
                }
                // 强制转换
                // (子类类型)父类引用
                // 适用于引用类型、值类型，但转换失败直接抛异常
                // 100%确定是 SmartWatch 时，才能强制转换
                //if (product is SmartWatch)
                //{
                //    SmartWatch watchs = (SmartWatch)product;
                //    Console.WriteLine($"手表品牌：{watchs.watchBrand}");
                //}
                //总结:
                // 传统 is：只判断，不转换
                // 现代 is：判断 + 自动转换 失败false
                // as：只转换，不判断，失败 null
            }
        }
    }
}
