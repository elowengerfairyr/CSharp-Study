using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 方法重载17
{
    internal class CoffeeOrder
    {
        private string _coffeeType;
        private int _sugarLevel;
        private string _orderTime;
        private double _price;

        public string CoffeeType { get => _coffeeType; set => _coffeeType = value; }
        public int SugarLevel
        {
            get => _sugarLevel;

            set
            {
                if (value < 0)
                {
                    _sugarLevel = 0;
                }
                else if (value > 5)
                {
                    _sugarLevel = 5;
                }
                else
                {
                    _sugarLevel = value;
                }
            }
        }
        public string OrderTime { get => _orderTime; set => _orderTime = value; }
        public double Price { get => _price; }
        public CoffeeOrder()
        {

        }

        public CoffeeOrder(string coffeeType, int sugarLevel)
        {
            _coffeeType = coffeeType;
            SugarLevel = sugarLevel; // 这里必须用属性，才能校验！(给带校验的属性赋值,触发校验)
            switch (coffeeType)
            {
                case "拿铁":
                    _price = 28;
                    break;
                case "美式":
                    _price = 22;
                    break;
                case "卡布奇诺":
                    _price = 30;
                    break;
            }
        }
        public void ShowOrderInfo()
        {
            Console.WriteLine($"订单信息：{CoffeeType} 咖啡 | 甜度：{SugarLevel} 级 | 价格：{Price} 元");
        }
        public void ShowOrderInfo(bool showTime)
        {
            string str = $"订单信息：{CoffeeType} 咖啡 | 甜度：{SugarLevel} 级 | 价格：{Price}元";
            string time = "";
            if (showTime)
            {
                 time = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            }
            Console.WriteLine(str);
            Console.WriteLine($"下单时间:{time}");

        }
    }
}
