using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 抽象方法与虚方法13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Noodle noodle = new Noodle("兰州拉面", "咸");
            Console.WriteLine(noodle);
            noodle.Make();
            noodle.Eat();
        }
    }
}
