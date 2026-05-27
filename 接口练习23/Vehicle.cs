using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 接口练习23
{
    internal abstract class Vehicle
    {
        public string Name { get; set; }
        public Vehicle(string name)
        {
            Name = name;
        }
        public abstract void Run();
    }
}
