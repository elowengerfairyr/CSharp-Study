using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 数组元素查找06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] list = new int[4];
            for (int i = 0; i < list.Length; i++)
            {
                Console.WriteLine($"请输入{i+1}的数");
                while (!int.TryParse(Console.ReadLine(),out list[i]) || list[i]<=0)
                {
                    Console.WriteLine("输入的值不合法");
                    Console.WriteLine($"请输入{i + 1}的数");
                }

            }
            string str = string.Join("、", list);
            Console.WriteLine($"当前角色技能ID列表：{str}");
            Console.WriteLine();
            Console.WriteLine("输入待查找的技能ID:");
            int targe;
            while (!int.TryParse(Console.ReadLine(), out targe) || targe <= 0)
            {
                Console.WriteLine("输入不合法，请重新输入技能ID：");
            }
            int count = 0;
            string indexStr = "";
            for (int i = 0; i < list.Length; i++)
            {
                if (list[i]== targe)
                {
                    count++;
                    indexStr+= i + "、";
                    
                }
                if (indexStr.EndsWith("、"))
                {
                    indexStr.TrimEnd('、');
                }

            }
            if (count > 0)
            {
                Console.WriteLine($"技能ID:{targe}存在，出现次数：{count}次，索引位置：{indexStr}");
            }
            else
            {
                Console.WriteLine($"技能ID:{targe} 不存在于角色技能列表中");
            }

        }
    }
}
