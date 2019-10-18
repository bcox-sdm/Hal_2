using System;

namespace Essentium.Config
{
    public class AxesUnits : Object
    {
        public const int X_CountsPerMM = 1000;
        public const int Y_CountsPerMM = 1000;
        public const int Z_CountsPerMM = 2000;
        public const int E_CountsPerMM = (int)(10000 / 85.678); //10,000 cnts/rev, 85.678mm/rev
        public static float[] CountsPerMM = new float[] { 1000, 1000, 2000, 116.71607f, 0, 0 };
    }
}
