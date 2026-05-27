using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 抽象方法与虚方法13
{
    internal class Noodle: Food
    {
        public Noodle()
        {
            
        }

        public Noodle(string foodName, string taste) : base(foodName, taste)
        {
        }

        public override void Make()
        {
            Console.WriteLine($"制作【{FoodName}】：和面→擀面→煮面→加调料，口味：{Taste}");
        }
    }
}
