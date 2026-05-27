using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashSet练习29
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HashSet<int> hashSet = new HashSet<int>();
            hashSet.Add(1);

            hashSet.Add(2);
            hashSet.Add(2);
            hashSet.Add(1);
        }
    }
}
