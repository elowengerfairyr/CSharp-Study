using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 计算器08
{
    internal class Caluate
    {
        public double Num1;
        public double Num2;
        public void JiSuan(int choice)
        {
            double result;
            switch (choice)
            {
                case 1:
                    result = Add();
                    break;
                case 2:
                    result = Minus();
                    break;
                case 3:
                    result = Multiple();
                    break;
                case 4:
                    result = Divide();
                    break;
                default:
                    Console.WriteLine("无效的运算符！");
                    result = 0;
                    break;
            }
            Console.WriteLine($"****运算结果为:{result}");
        }
        public double Add()
        {
            return Num1 + Num2;
        }
        public double Minus()
        {
            return Num1 - Num2;
        }
        public double Multiple()
        {
            return Num1 * Num2;
        }
        public double Divide()
        {
            if (Num2 == 0)
            {
                Console.WriteLine("除数不能为0");
                return 0;
            }
            return Num1 / Num2;
        }
    }
}
