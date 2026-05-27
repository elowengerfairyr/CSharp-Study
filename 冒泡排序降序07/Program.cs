using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 冒泡排序降序07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("请输入数字");
            int[] arrayList = new int[7];
            int num;
            //  { 56, 32, 89, 15, 77, 29, 44 }
            for (int i = 0; i < arrayList.Length; i++)
            {

                while (true)
                {
                    Console.WriteLine($"请输入第{i + 1}个数");
                    if (int.TryParse(Console.ReadLine(), out num))
                    {

                        arrayList[i] = num;
                        break;
                    }
                    Console.WriteLine("输入的值不合法");
                //}
                //Console.WriteLine($"请输入第{i + 1}个数");
                //while (!int.TryParse(Console.ReadLine(), out  num))
                //{
                //    Console.WriteLine("输入的值不合法");
                //}
                //arrayList[i] = num;
            }
            string str1 = string.Join(",", arrayList);
            Console.WriteLine($"排序前:{str1}");
            Array.Sort(arrayList);
            Array.Reverse(arrayList);
            string str2 = string.Join(",", arrayList);
            Console.WriteLine($"排序后:{str2}");
        }
    }
}
