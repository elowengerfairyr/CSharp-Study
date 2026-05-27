using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayList练习25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList arrayList = new ArrayList();
            arrayList.Add("29");
            arrayList.Add(2);
            arrayList.Add(6.3);
            arrayList.Add(true);
            arrayList.Add(32);
            arrayList.Insert(2, "我是插入的");
            arrayList.RemoveAt(0);
            Console.WriteLine($"IndexOf:{arrayList.IndexOf(32)}"); 
            foreach (var item in arrayList)
            {
                Console.WriteLine(item+",");
            }
            Console.WriteLine($"count:{arrayList.Count},Capacity:{arrayList.Capacity}");
            arrayList.Clear();
            Console.WriteLine(arrayList.Count);
        }
    }
}
