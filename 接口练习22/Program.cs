using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 接口练习22
{
    internal class Program
    {
        static void Main(string[] args)
        {
            VisionDetector visionDetector1 = new VisionDetector(new BaslerCamera("Basler"),new CodeAlgorithm());
            visionDetector1.StartDetect();
            VisionDetector visionDetector2 = new VisionDetector(new HikCamera("Hik"), new DefectAlgorithm());
            visionDetector2.StartDetect();
        }
    }
}
