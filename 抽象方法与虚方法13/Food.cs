using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 抽象方法与虚方法13
{
    internal abstract class Food
    {
        public string FoodName { get; set; }
        public string Taste { get; set; }
       
       
        public Food()
        {
            
        }

        public Food(string foodName, string taste)
        {
            FoodName = foodName;
            Taste = taste;
        }
        public abstract void Make();
        public virtual void Eat()
        {
            Console.WriteLine($"享用美食：{FoodName}");
        }
    }
}
