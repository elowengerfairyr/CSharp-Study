using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Dictionary练习28
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, Phone> dictionary = new Dictionary<int, Phone>();
            Phone phone1 = new Phone("苹果","x13",5000);
            Phone phone2 = new Phone("vivo", "v1", 3000);
            Phone phone3 = new Phone("oppo", "o1", 2000);
            dictionary.Add(1, phone1);
            dictionary.Add(2, phone2);
            dictionary.Add(3, phone3);
            if (dictionary.ContainsKey(1))
            {
                Console.WriteLine(dictionary[2]);
            }
            foreach (var item in dictionary)
            {
               Console.WriteLine($"产品编号: {item.Key}, {item.Value}");
            }
            //foreach (KeyValuePair<int, Phone> kvp in dictionary)
            //{
            //   Console.WriteLine($"产品编号: {kvp.Key}, {kvp.Value}");
            //}
            dictionary.Remove(3);
            Console.WriteLine(dictionary.Count);
        }
    }
}
