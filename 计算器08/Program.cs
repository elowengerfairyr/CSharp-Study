using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 计算器08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("请选择运算符:1.加法,2.减法,3.乘法,4.除法");
            int choice ;
            while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice >4)
            {
                Console.WriteLine("输入的编号不合法重新输入");
            }
            Caluate caluate = new Caluate();
            double[] arrayList = new double[2];
            for (int i = 0; i < arrayList.Length; i++)
            {
                Console.Write($"请输入第{i+1}个数:");
                double value;
                while (!double.TryParse(Console.ReadLine(), out value))
                {
                    Console.WriteLine("输入的编号不合法");
                }
                if (i==0)
                {
                    caluate.Num1 = value;
                }
                else if (i==1)
                {
                    caluate.Num2 = value;
                }
            }
            caluate.JiSuan(choice);




        }
    }
}
