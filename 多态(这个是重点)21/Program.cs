using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 多态_这个是重点_21
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Chef chef = new Chef();
            // 左边：Food 父类  右边：ChineseFood 子类
            Food food1 = chef.ChooseFood(1);
            Food food2 = chef.ChooseFood(2);
            chef.CookFood(food1);
            chef.CookFood(food2);
        }
    }
}
