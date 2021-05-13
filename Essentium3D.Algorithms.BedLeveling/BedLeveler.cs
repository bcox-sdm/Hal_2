using Essentium3D.Algorithms.BedLeveling.Structs;
using Essentium3D.Algorithms.BedLeveling.Structs_Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;



namespace Essentium3D.Algorithms.BedLeveling
{

    public class BedLeveler
    {

        //Fields
        private Vector3 _Z1, _Z2, _Z3, _origin;
        private MachineBedParams _machineBed;

        /// <summary>
        /// Ctor used to load Bed Parameters
        /// </summary>
        /// <param name="method"></param>
        public BedLeveler()
        {
            InitializeBedParameters();
        }


        /// <summary>
        /// Returns double array [z1_offset, z2_offset, z3_offset] based on three samples. 
        /// Conditions are that the three points form a triangle 
        ///         p2
        ///     p1      p3
        /// Y↑
        ///   X→
        /// </summary>
        /// <param name="p1"> Sample point 1</param>
        /// <param name="p2"> Sample point 2</param>
        /// <param name="p3"> Sample point 3</param>
        /// <returns></returns>
        public double[] ThreePointBedLevel(Vector3 p1, Vector3 p2, Vector3 p3)
        {
            Vector3 vectorP1P2 = p2 - p1;
            Vector3 vectorP1P3 = p3 - p1;

            Vector3 normVec = Vector3.Normalize(Vector3.Cross(vectorP1P3, vectorP1P2));

            // Obtain vectors for support points
            Vector3 vectorZ1Z2 = _Z2 - _Z1;
            Vector3 vectorZ1Z3 = _Z3 - _Z1;

            //Obtain direction cosines
            double theta2, theta3;
            theta2 = GetAngle(normVec, vectorZ1Z2) + ConvertDegToRad(90);
            theta3 = GetAngle(normVec, vectorZ1Z3) + ConvertDegToRad(90); ;

            //Find Offset
            double k = normVec.X * (p1.X + _origin.X) + normVec.Y * (p1.Y + _origin.Y) + normVec.Z * p1.Z;
            double zOffset = (1 / normVec.Z) * (k - normVec.X * _Z1.X - normVec.Y * _Z1.Y);

            //Convert to 2d vectors
            Vector2 vecZ1Z2_2d = new Vector2(vectorZ1Z2.X, vectorZ1Z2.Y);
            Vector2 vecZ1Z3_2d = new Vector2(vectorZ1Z3.X, vectorZ1Z3.Y);

            // Calculate change in positions
            double z1_offset = -zOffset; // +shim
            double z2_offset = vecZ1Z2_2d.Length() * Math.Tan(theta2);
            double z3_offset = vecZ1Z3_2d.Length() * Math.Tan(theta3);

            return new double[] { z1_offset, z2_offset, z3_offset };
        }

        /// <summary>
        /// Returns double array [z1_offset, z2_offset, z3_offset] based on N samples. 
        /// Conditions are that the three points form a triangle 
        ///         p2       pN
        ///     p1      p3
        /// Y↑
        ///   X→
        /// </summary>
        /// <param name="points"> Sample points</param>
        /// <returns></returns>
        public double[] NPointBedLevel(List<Vector3> points, List<Vector3> screwCrdnts)
        {
            if (points.Count < 2)
            {
                // Need a message and return out of function. - Alexi
            }

            float xAve = 0;
            float yAve = 0;
            float zAve = 0;

            foreach (Vector3 point in points)
            {
                xAve += point.X;
                yAve += point.Y;
                zAve += point.Z;
            }
            xAve /= points.Count;
            yAve /= points.Count;
            zAve /= points.Count;

            float xxSum = 0;
            float xySum = 0;
            float xhSum = 0;
            float yySum = 0;
            float yhSum = 0;
            float diffX = 0;
            float diffY = 0;
            float diffZ = 0;
            foreach (Vector3 point in points)
            {
                diffX = point.X - xAve;
                diffY = point.Y - yAve;
                diffZ = point.Z - zAve;
                xxSum += diffX * diffX;
                xySum += diffX * diffY;
                xhSum += diffX * diffZ;
                yySum += diffY * diffY;
                yhSum += diffY * diffZ;
            }
            float det = xxSum * yySum - xySum * xySum;
            float barX = 0;
            float barY = 0;
            float barH = 0;
            float barA0 = 0;
            float barA1 = 0;
            if (det != 0)
            {
                barX = xAve;
                barY = yAve;
                barH = zAve;
                barA0 = (yySum * xhSum - xySum * yhSum) / det;
                barA1 = (xxSum * yhSum - xySum * xhSum) / det;
            }
            else
            {
                // Need a message and return out of function. - Alexi
            }

            float A0 = barA0;
            float A1 = barA1;
            float B0 = barH - barA0 * barX - barA1 * barY;

            Vector3 planeNorm = new Vector3(-A0, -A1, 1);
            planeNorm = Vector3.Normalize(planeNorm);

            Vector3 z1Crdnts = screwCrdnts[0];
            Vector3 z2Crdnts = screwCrdnts[1];
            Vector3 z3Crdnts = screwCrdnts[2];
            Vector3 zOCrdnts = screwCrdnts[3];

            double z1_Offset = B0 + (-planeNorm.X * (z1Crdnts.X - zOCrdnts.X) - planeNorm.Y * (z1Crdnts.Y - zOCrdnts.Y)) / planeNorm.Z;

            double z2_Offset = (-planeNorm.X * z2Crdnts.X - planeNorm.Y * z2Crdnts.Y) / planeNorm.Z;
            double z3_Offset = (-planeNorm.X * z3Crdnts.X - planeNorm.Y * z3Crdnts.Y) / planeNorm.Z;

            // Set Z1_offset to opposite direction to properly compensate. 
            z1_Offset *= -1;

            return new double[] { z1_Offset, z2_Offset, z3_Offset };
        }
        public double[] NPointBedLevel(List<double[]> points, List<double[]> screwCrdnts, out double[] plneNorm, out double b0)
        {
            if(points.Count < 2)
            {
                // Need a message and return out of function. - Alexi
            }

            double xAve = 0;
            double yAve = 0;
            double zAve = 0;
            
            foreach (double[] point in points)
            {
                xAve += point[0];
                yAve += point[1];
                zAve += point[2];
            }
            xAve /= points.Count;
            yAve /= points.Count;
            zAve /= points.Count;

            double xxSum = 0;
            double xySum = 0;
            double xhSum = 0;
            double yySum = 0;
            double yhSum = 0;
            double diffX = 0;
            double diffY = 0;
            double diffZ = 0;
            foreach (double[] point in points)
            {
                diffX = point[0] - xAve;
                diffY = point[1]- yAve;
                diffZ = point[2] - zAve;
                xxSum += diffX * diffX;
                xySum += diffX * diffY;
                xhSum += diffX * diffZ;
                yySum += diffY * diffY;
                yhSum += diffY * diffZ;
            }
            double det = xxSum * yySum - xySum * xySum;
            double barX = 0;
            double barY = 0;
            double barH = 0;
            double barA0 = 0;
            double barA1 = 0;
            if (det != 0)
            {
                barX = xAve;
                barY = yAve;
                barH = zAve;
                barA0 = (yySum * xhSum - xySum * yhSum) / det;
                barA1 = (xxSum * yhSum - xySum * xhSum) / det;
            }
            else
            {
                // Need a message and return out of function. - Alexi
            }

            double A0 = barA0;
            double A1 = barA1;
            double B0 = barH - barA0 * barX - barA1 * barY;
            b0 = B0; // Output B0. 

            double[] planeNorm = new double[] { -A0, -A1, 1 };
            planeNorm = NormalizeArray(planeNorm);

            plneNorm = planeNorm; // Output plane norm. 

            double[] z1Crdnts = screwCrdnts[0];
            double[] z2Crdnts = screwCrdnts[1];
            double[] z3Crdnts = screwCrdnts[2];
            double[] zOCrdnts = screwCrdnts[3];

            double z1_Offset = B0 + (-planeNorm[0] * (z1Crdnts[0] - zOCrdnts[0]) - planeNorm[1] * (z1Crdnts[1] - zOCrdnts[1])) / planeNorm[2];

            double z2_Offset = (-planeNorm[0] * z2Crdnts[0] - planeNorm[1] * z2Crdnts[1])/planeNorm[2];
            double z3_Offset = (-planeNorm[0] * z3Crdnts[0] - planeNorm[1] * z3Crdnts[1]) / planeNorm[2];

            // Set Z1_offset to opposite direction to properly compensate. 
            z1_Offset *= -1;

            return new double[] { z1_Offset, z2_Offset, z3_Offset };
        }

        public double[] NormalizeArray(double[] array)
        {
            //double sumSqr = 0;
            //for (int i = 0; i < array.Length; i++)
            //{
            //    sumSqr += Math.Pow(array[i], 2);
            //}

            //sumSqr = Math.Sqrt(sumSqr);

            double mag = Magnitude(array);
            
            for (int i = 0; i < array.Length; i++)
            {
                array[i] /= mag;

            }

            return array;
        }

        /// <summary>
        /// Returns the cross product of the input vectors
        /// </summary>
        /// <param name="vect_A"></param>
        /// <param name="vect_B"></param>
        /// <returns></returns>
        public double[] CrossProduct(double[] vect_A, double[] vect_B)
        {
            double[] crossProd = new double[3];
            crossProd[0] = vect_A[1] * vect_B[2]
                         - vect_A[2] * vect_B[1];
            crossProd[1] = vect_A[2] * vect_B[0]
                         - vect_A[0] * vect_B[2];
            crossProd[2] = vect_A[0] * vect_B[1]
                         - vect_A[1] * vect_B[0];

            return crossProd;
        }

        /// <summary>
        /// Returns the dot product of input vectors. Vectors must be the same size. 
        /// </summary>
        /// <param name="vect_A"></param>
        /// <param name="vect_B"></param>
        /// <returns></returns>
        public double DotProduct(double[] vect_A, double[] vect_B)
        {
            double mag_A = Magnitude(vect_A);
            double mag_B = Magnitude(vect_B);

            double dotProd = 0;
            for (int i = 0; i < vect_A.Length; i++)
            {
                dotProd += vect_A[i] * vect_B[i];
            }

            return dotProd;
        }

        /// <summary>
        /// Returns the angle between input vectors. Vectors must be the same size. 
        /// </summary>
        /// <param name="vect_A"></param>
        /// <param name="vect_B"></param>
        /// <returns></returns>
        public double AngleBetweenVectors(double[] vect_A, double[] vect_B)
        {
            double mag_A = Magnitude(vect_A);
            double mag_B = Magnitude(vect_B);

            double dotProd = DotProduct(vect_A, vect_B);

            double angle = Math.Acos(dotProd / (mag_A * mag_B));

            return angle;
        }
        /// <summary>
        /// Returns the magnitude of a vector
        /// </summary>
        /// <param name="vect_A"></param>
        /// <returns></returns>
        public double Magnitude(double [] vect_A)
        {
            double sum = 0;
            for (int i = 0; i < vect_A.Length; i++)
            {
                sum += Math.Pow(vect_A[i], 2);
            }
            double magnitude = Math.Sqrt(sum);

            return magnitude;
        }
        /// <summary>
        /// Initialize the Machine State variables from <paramref name="jsonFile"/>
        /// </summary>
        /// <param name="jsonFile"></param>
        public void InitializeBedParametersFromJsonFile(string jsonFile)
        {
            _machineBed = new MachineBedParams();
            using (FileStream s = File.Open(jsonFile, FileMode.Open))
            using (StreamReader sr = new StreamReader(s))
            {
                string jsonFileData = sr.ReadToEnd();
                _machineBed = JsonSerializer.Deserialize<MachineBedParams>(jsonFileData);
            }

            //Assuming current plane is flat support points at 0
            _Z1 = new Vector3((float)_machineBed.Z1Screw[0], (float)_machineBed.Z1Screw[1], 0.0f);
            _Z2 = new Vector3((float)_machineBed.Z2Screw[0], (float)_machineBed.Z3Screw[1], 0.0f);
            _Z3 = new Vector3((float)_machineBed.Z3Screw[0], (float)_machineBed.Z3Screw[1], 0.0f);
        }

        /// <summary>
        /// Initialize the Machine State variables from Default File
        /// </summary>
        public void InitializeBedParameters()
        {
            _machineBed = new MachineBedParams();
            var assembly = Assembly.GetExecutingAssembly();
            var resourceName = "Essentium3D.Algorithms.BedLeveling.Configuration.defaultBedParams.json";
            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            using (StreamReader reader = new StreamReader(stream))
            {
                string jsonFile = reader.ReadToEnd();
                _machineBed = JsonSerializer.Deserialize<MachineBedParams>(jsonFile);
            }
            //Assuming current plane is flat support points at 0
            _Z1 = new Vector3((float)_machineBed.Z1Screw[0], (float)_machineBed.Z1Screw[1], 0.0f);
            _Z2 = new Vector3((float)_machineBed.Z2Screw[0], (float)_machineBed.Z2Screw[1], 0.0f);
            _Z3 = new Vector3((float)_machineBed.Z3Screw[0], (float)_machineBed.Z3Screw[1], 0.0f);
            _origin = new Vector3((float)_machineBed.HomeSensor[0], (float)_machineBed.HomeSensor[1], 0.0f);
        }

        /// <summary>
        /// Returns angle in radians between two Vectors 3D
        /// </summary>
        /// <param name="v1"></param>
        /// <param name="v2"></param>
        /// <returns></returns>
        private double GetAngle(Vector3 v1, Vector3 v2)
        {
            double dirCos = Vector3.Dot(v1, v2) / (v1.Length() * v2.Length());
            return Math.Acos(dirCos);
        }

        /// <summary>
        /// Returns radians from degrees <paramref name="deg"/>
        /// </summary>
        /// <param name="deg"></param>
        /// <returns></returns>
        private double ConvertDegToRad(double deg)
        {
            return deg * Math.PI / 180;
        }

        /// <summary>
        /// Return degrees from radias <paramref name="rad"/>
        /// </summary>
        /// <param name="rad"></param>
        /// <returns></returns>
        public static double ConvertRadToDeg(double rad)
        {
            return rad * 180 / Math.PI;
        }
    }
}

