using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 多态_这个是重点_21
{
    internal class WesternFood : Food
    {
        public WesternFood()
        {
            
        }
        public WesternFood(string foodName) : base(foodName)
        {
        }

        public override void Cook()
        {
            Console.WriteLine($"西式烹饪 {FoodName}：低温慢烤");
        }
    }
}
