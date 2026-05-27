using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 多态_这个是重点_21
{
    internal class Chef
    {
        // 表面调用父类 Cook 实际自动调用子类重写的 Cook
        public void CookFood(Food food)
        {
            food.Cook();
        }
        // 返回类型是：Food（父类）
        public Food ChooseFood(int type)
        {
            if(type == 1)
            {
                return new ChineseFood("宫保鸡丁");
            } else if(type == 2)
            {
                return new WesternFood("牛排");
            }
            //return null; 不推荐这个写法
            throw new ArgumentException("无效的食物类型");
        }
    }
}
