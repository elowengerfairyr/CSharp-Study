using System;

namespace 循环练习04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] name = new string[2];
            int[] xi = new int[2];       // 稀有度 1 或 2
            double[] price = new double[2];

            for (int i = 0; i < 2; i++)
            {
                Console.WriteLine($"===请输入第{i+1}===");
                Console.WriteLine("请输入名称");
                name[i] = Console.ReadLine();
                Console.WriteLine("请输入稀有度");
                while (!int.TryParse(Console.ReadLine(), out xi[i]) || xi[i] > 2 || xi[i] < 1)
                {
                    Console.WriteLine("请输入1或者2");
                }
                Console.WriteLine("请输入价格");
                while (!double.TryParse(Console.ReadLine(), out price[i]) || price[i] <= 0)
                {
                    Console.WriteLine("请输入大于0的值");
                }
            }

            // 输出
            for (int i = 0; i < 2; i++)
            {
                string str = "";
                switch (xi[i])
                {
                    case 1:
                        str = "1级(普通)";
                        break;
                    case 2:
                        str = "2级(罕见)";
                        break;
                }
                Console.WriteLine($"盲盒{i + 1}：名称：{name[i]}，稀有度：{str}，价格：{price[i]:F2}元");
            }
        }
    }
}