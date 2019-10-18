using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium.Converter
{
    public class MotionStatus
    {
        public int activeTool;
        public float[] destination = new float[4];
        public float[] currentPosition = new float[4];
        public bool XYZrelativeMode = false;
        public bool ErelativeMode = false;
        public float feedrate;
        public float ZsafeHoming;
        



    }

}
