using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 接口练习24
{
    internal class BikeTool : IDeliveryTool
    {
        public void Move()
        {
            Console.WriteLine("自行车工具");
        }
    }
}
