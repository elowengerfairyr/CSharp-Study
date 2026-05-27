using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 接口练习22
{
    internal class BaslerCamera : Camera
    {
        public BaslerCamera(string brand) : base(brand)
        {
        }

        public override void GrabImage()
        {
            Console.WriteLine("Basler相机");
        }
    }
}
