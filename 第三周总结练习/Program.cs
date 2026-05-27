using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 第三周总结练习
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[]list = new int[3];
            int sum = 0;
            for (int i = 0; i < list.Length; i++)
            {
                Console.WriteLine($"请输入第{i+1}次:");
                list[i] = int.Parse(Console.ReadLine());
                sum += list[i];
            }
            Console.WriteLine($"输入的平均值{sum/ list.Length}");
            Console.WriteLine();
            Console.WriteLine("每一次输入的值:");
            string str = string.Join(",", list);
            Console.Write(str);
            string[] arr = str.Split(',');
            //Console.Write(arr); // 切记不能直接打印数组 这种是不对的
            //foreach(var item in  arr) {
            //    Console.Write(item + " ");
            //}
        }
    }
}
