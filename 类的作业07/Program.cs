using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 类的作业07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ComputerInfo computerInfo = new ComputerInfo();
            computerInfo.Cpu = "1026";
            computerInfo.ZhuBan = "很好的";
            computerInfo.XianShiQi = "很实用的";
            computerInfo.ShowInfo();

    }
    }
}
