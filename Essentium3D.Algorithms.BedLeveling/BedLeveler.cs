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
            _Z2 = new Vector3((float)_machineBed.Z2Screw[0], (float)_machineBed.Z3Screw[1], 0.0f);
            _Z3 = new Vector3((float)_machineBed.Z3Screw[0], (float)_machineBed.Z3Screw[1], 0.0f);
            _origin = new Vector3((float)_machineBed.HomeSensor[0], (float)_machineBed.HomeSensor[1], (float)_machineBed.HomeSensor[2]);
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

