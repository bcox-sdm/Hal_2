using System;
using System.Numerics;

namespace Essentium3D.Agito.Domain.Utilities
{
    public static class AngleUtilities
    {
        public static double ConvertDegToRad(double deg)
        {
            return deg * Math.PI / 180;
        }

        public static double ConvertRadToDeg(double rad)
        {
            return rad * 180 / Math.PI;
        }

        public static double GetAngle(Vector3 v1, Vector3 v2)
        {
            double dirCos = Vector3.Dot(v1, v2) / (v1.Length() * v2.Length());
            return Math.Acos(dirCos);
        }
    }
}
