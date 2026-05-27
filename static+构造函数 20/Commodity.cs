using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace static_构造函数_20
{
    internal class Commodity
    {
        private static int _totalStock = 0;
        private string _commodityName;
        private int _singleStock;
        public static int TotalStock { get => _totalStock; }
        public Commodity()
        {
            
        }

        public Commodity(string commodityName, int singleStock)
        {
            _commodityName = commodityName;
            _singleStock = singleStock;
            _totalStock += _singleStock;
           
        }
        public static void ShowTotalStock()
        {
            Console.WriteLine($"所有商品总库存：{TotalStock} 件"); // 这个是读取的用公共属性
        }
    }
}
