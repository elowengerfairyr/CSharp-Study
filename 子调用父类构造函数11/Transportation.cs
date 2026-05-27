using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 子调用父类构造函数11
{
    internal class Transportation
    {
        public string TransportName { get; set; }
        public int MaxSpeed {  get; set; }
        public void ShowTransportInfo()
        {
            Console.WriteLine($"交通工具：{TransportName}，最大时速：{MaxSpeed} km/h");
        }
    }
}
