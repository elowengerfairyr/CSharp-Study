using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 多态_这个是重点_21
{
    internal class Food
    {
        private string _foodName;
        public string FoodName { get => _foodName; set => _foodName = value; }
        public Food()
        {
            
        }
        public Food(string foodName)
        {
            _foodName = foodName;
        }
        public virtual void Cook()
        {
            Console.WriteLine($"烹饪 {FoodName}");
        }
    }
}
