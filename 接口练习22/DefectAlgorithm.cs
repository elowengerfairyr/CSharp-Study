using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 接口练习22
{
    internal class DefectAlgorithm : IAlgorithm
    {
        public void Process()
        {
            Console.WriteLine("缺陷检测");
        }
    }
}
