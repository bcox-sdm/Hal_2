using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.HSE_Components
{
    public struct MoveToPointCommand
    {
        public double X, Y, Z;
        public double XYSpeed;
        public double ZSpeed;

        public MoveToPointCommand(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
            XYSpeed = 0;
            ZSpeed = 0;
        }

        public MoveToPointCommand(double x, double y, double z, double xySpeed = 0, double zSpeed = 0) : this(x,y,z)
        {
            Z = z;
            XYSpeed = xySpeed;
            ZSpeed = zSpeed;
        }


    }
}
