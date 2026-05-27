using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 对象的方法练习09
{
    internal class Month
    {
        public string GetMonth(int month)
        {
            string info="";
            switch (month)
            {
                case 1:
                case 2:
                case 3:
                    info = "春季";
                    break;
                case 4:
                case 5:
                case 6:
                    info = "夏季";
                    break;
                case 7:
                case 8:
                case 9:
                    info = "秋季";
                    break;
                case 10:
                case 11:
                case 12:
                    info = "冬季";
                    break;
            }
            return info;
        }
    }
}
