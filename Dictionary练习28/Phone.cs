using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dictionary练习28
{
    internal class Phone
    {
        public string Brand { get; set; }
        public string XingHao { get; set; }
        public int Price { get; set; }
        public Phone()
        {
            
        }

        public Phone(string brand, string xingHao, int price)
        {
            Brand = brand;
            XingHao = xingHao;
            Price = price;
        }

        public override string ToString()
        {
            return $"手机品牌:{Brand},型号:{XingHao},价格:{Price}";
        }
    }
}
