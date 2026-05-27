using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 对象的方法练习09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("请输入月份");
            int value;
            while (!int.TryParse(Console.ReadLine(), out value) || value > 12 || value < 1)
            {
                Console.WriteLine("输入不合法,请输入1-12的数字");
            }
            Month month = new Month();
            string result = month.GetMonth(value);
            Console.WriteLine($"该季节为:{result}");
        }
    }
}
