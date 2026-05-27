using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 接口练习22
{
    internal class VisionDetector
    {
        private Camera _camera;
        private IAlgorithm _algorithm;
        public VisionDetector(Camera camera, IAlgorithm algorithm)
        {
            _camera = camera;
            _algorithm = algorithm;
        }
        public void StartDetect()
        {
            _camera.GrabImage();
            _algorithm.Process();
        }
    }
}
