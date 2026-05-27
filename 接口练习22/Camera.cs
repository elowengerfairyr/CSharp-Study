using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 接口练习22
{
    internal abstract class Camera
    {
        public string Brand {get; set;}
        public Camera(string brand)
        {
            Brand = brand;
        }
        public abstract void GrabImage();
    }
}
