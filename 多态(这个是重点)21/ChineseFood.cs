using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 多态_这个是重点_21
{
    internal class ChineseFood : Food
    {
        public ChineseFood()
        {
            
        }
        public ChineseFood(string foodName) : base(foodName)
        {
        }

        public override void Cook()
        {
            Console.WriteLine($"中式烹饪 {FoodName}：大火快炒");
        }
        
        
    }
}
