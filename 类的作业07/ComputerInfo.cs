using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 类的作业07
{
    internal class ComputerInfo
    {
        public string Cpu;
        public string ZhuBan;
        public string XianShiQi;
      
        public void ShowInfo()
        {
            Console.WriteLine($"CPU:{Cpu},ZhuBan:{ZhuBan},XianShiQi:{XianShiQi}");
        }
    }
}
