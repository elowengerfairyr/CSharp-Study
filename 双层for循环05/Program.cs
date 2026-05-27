using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 双层for循环05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] carNames = new string[2] { "甲壳虫经典款", "菲亚特500复古版" };
            double[] car1Params = new double[3];
            double[] car2Params = new double[3];
            string[] paramsName = new string[3] { "加速时间", "油耗", "轴距" };
            for (int i = 0; i < car1Params.Length; i++)
            {
                Console.WriteLine($"===请输入{paramsName[i]}指标===");
                for (int j = 0; j < carNames.Length; j++)
                {
                    Console.WriteLine($"请输入{carNames[j]}的{paramsName[i]}");
                    double value;
                    while (!double.TryParse(Console.ReadLine(), out value) || value <= 0)
                    {
                        Console.WriteLine("输入不合法");
                        Console.WriteLine($"请输入{carNames[j]}的{paramsName[i]}");
                    }
                    if (j == 0)
                    {
                        car1Params[i] = value;
                    }
                    else if (j == 1)
                    {
                        car2Params[i] = value;
                    }

                }
            }
            Console.WriteLine(string.Join(",", car1Params));
            double average1 = car1Params.Average();
            double average2 = car2Params.Average();
            double average = car1Params.Sum() + car2Params.Sum();
            Console.WriteLine($"{carNames[0]}的平均性能是{average1:F1}");
            Console.WriteLine($"{carNames[1]}的平均性能是{average2:F1}");
            Console.WriteLine($"平均值:{(average / 6):F1}");


        }
    }
}


