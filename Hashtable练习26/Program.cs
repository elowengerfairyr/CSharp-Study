using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hashtable练习26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Hashtable hashtable = new Hashtable();
            hashtable.Add(1, "郑州");
            hashtable.Add(2, "洛阳");
            hashtable.Add(3, "开封");
            hashtable.Add(4, "周口");
            if (hashtable.ContainsKey(1))
            {
                Console.WriteLine("包含1的编码");
            }
            Console.WriteLine(hashtable[4]);
            foreach (DictionaryEntry item in hashtable)
            {
                Console.WriteLine($"键：{item.Key}，值：{item.Value}");
            }
            Console.WriteLine(hashtable.Count);
            hashtable.Remove(2);
            Console.WriteLine(hashtable.Count);



        }
    }
}
