using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 奇数天累加01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //int days, oddDaySalesSum = 0;
            //Console.WriteLine("请输入大于等于1的正整数");
            //while (true)
            //{
            //    if (int.TryParse(Console.ReadLine(), out days) && days >= 1)
            //    {
            //        break;
            //    }
            //    else
            //    {
            //        Console.WriteLine("输入错误，请重新输入！");
            //    }
            //}
            //for (int i = 1; i <= days; i++)
            //{
            //    if (i % 2 == 0)
            //    {
            //        continue;
            //    }
            //    Console.WriteLine($"请输入第{i}天的量:");
            //    oddDaySalesSum += int.Parse(Console.ReadLine());
            //}
            //Console.WriteLine($"1 到 {days} 天中奇数天的特产总销量为：{oddDaySalesSum} 件");



            int oddDaySalesSum = 0;
            int days;
            Console.WriteLine("请输入大于等于1的正整数");
            while (!int.TryParse(Console.ReadLine(), out days) || days < 1)
            {
                Console.WriteLine("输入错误，请重新输入！");
            }
            for (int i = 1; i <= days; i++)
            {
                if (i % 2 == 0)
                {
                    continue;
                }
                Console.WriteLine($"请输入第{i}的值:");
                oddDaySalesSum += int.Parse(Console.ReadLine());

            }
            Console.WriteLine($"1 到 {days} 天中奇数天的特产总销量为：{oddDaySalesSum} 件");
        }
    }
}
