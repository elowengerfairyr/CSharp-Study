using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 对象的方法10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Year year = new Year();
            Console.WriteLine("请输入一个年份");
            int value;
            while (!int.TryParse(Console.ReadLine(),out value))
            {
                Console.WriteLine("输入和年份不合法");
            }
            bool isYear = year.IsLeapYear(value);
            Console.WriteLine(isYear?"是闰年":"不是闰年");
        }
    }
}
