using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;


namespace Essentium
{
    namespace Control
    {
        public class BedLeveler : Object
        {
            //Fields
            private Vector3 _Z1, _Z2, _Z3, _home;
            private Vector3 _p1, _p2, _p3, _p1Initial, _p2Initial, _p3Initial;
            private List<Vector3> _points;
            private float _shim; public float Shim { get { return _shim; } set { _shim = value; } }
            private double _z1_offset, _z2_offset, _z3_offset;
            private HSE_Master _parent;
            private HSE_Slave _slave;
            private Vector2 _origin, _z1Center, _z2Center, _z3Center;

            public BedLeveler(float shim, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 home, float safeDistance, HSE_Master parent, HSE_Slave slave)
            {
                /// All units in um
                _shim = shim;
                _p1Initial = _p1 = new Vector3(p1, safeDistance);
                _p2Initial = _p2 = new Vector3(p2, safeDistance);
                _p3Initial = _p3 = new Vector3(p3, safeDistance);
                _home = new Vector3(home, safeDistance);
                _points = new List<Vector3> { _p1, _p2, _p3 };
                _parent = parent;
                _slave = slave;
                _origin = _parent.homeToZ1Distance;
                _z1Center = new Vector2(0, 0);
                _z2Center = _parent.Z2ToZ1Distance;
                _z3Center = _parent.Z3ToZ1Distance;

                //Assuming current plane is flat support points at 0
                _Z1 = new Vector3(_z1Center, 0.0f);
                _Z2 = new Vector3(_z2Center, 0.0f);
                _Z3 = new Vector3(_z3Center, 0.0f);

                //Always start with small jog distance for z
                _parent.JogZDistance = 10000;
            }

            //Parameters

            public Vector3 P1 { get { return _p1Initial; } }
            public Vector3 P2 { get { return _p2Initial; } }
            public Vector3 P3 { get { return _p3Initial; } }
            public Vector3 Home { get { return _home; } }
            public List<Vector3> Points { get { return _points; } }
            public double Z1_Offset { get { return _z1_offset; } }
            public double Z2_Offset { get { return _z2_offset; } }
            public double Z3_Offset { get { return _z3_offset; } }

            public float P1_Z { get { return _p1.Z; } set { _p1.Z = value; } }
            public float P2_Z { get { return _p2.Z; } set { _p2.Z = value; } }
            public float P3_Z { get { return _p3.Z; } set { _p3.Z = value; } }


            //Methods
            public void AdjustBedLevel()
            {
                _parent.Z.SetPosition((int)(_parent.Z.Pos * 2) + (int)(_z1_offset * 2)); //method is in counts
                //_slave.Z2_Offset = _slave.Z2_Offset - _z3_offset / 1000; //method is in mm
                //_slave.Z3_Offset = _slave.Z3_Offset - _z3_offset / 1000; //method is in mm

                _slave.Z2_Offset = _slave.Z2_Offset + _z2_offset ; //method is in um
                _slave.Z3_Offset = _slave.Z3_Offset + _z3_offset ; //method is in um
            }

            

            public double[] CalculateBedLevel()
            {
                Vector3 vectorP1P2 = _p2 - _p1;
                Vector3 vectorP1P3 = _p3 - _p1;

                Vector3 normVec = Vector3.Normalize(Vector3.Cross(vectorP1P3, vectorP1P2));

                // Obtain vectors for support points
                Vector3 vectorZ1Z2 = _Z2 - _Z1;
                Vector3 vectorZ1Z3 = _Z3 - _Z1;

                //Obtain direction cosines
                double theta2, theta3;
                theta2 = GetAngle(normVec, vectorZ1Z2) + ConvertDegToRad(90);
                theta3 = GetAngle(normVec, vectorZ1Z3) + ConvertDegToRad(90); ;

                //Find Offset
                double k = normVec.X * (_p1.X + _origin.X) + normVec.Y * (_p1.Y + _origin.Y) + normVec.Z * _p1.Z;
                double zOffset = (1 / normVec.Z) * (k - normVec.X * _Z1.X - normVec.Y * _Z1.Y);

                //Convert to 2d vectors
                Vector2 vecZ1Z2_2d = new Vector2(vectorZ1Z2.X, vectorZ1Z2.Y);
                Vector2 vecZ1Z3_2d = new Vector2(vectorZ1Z3.X, vectorZ1Z3.Y);

                // Calculate change in positions
                _z1_offset = -zOffset+_shim; // +shim
                _z2_offset = vecZ1Z2_2d.Length() * Math.Tan(theta2);
                _z3_offset = vecZ1Z3_2d.Length() * Math.Tan(theta3);

                return new double[] { _z1_offset, _z2_offset, _z3_offset };
            }

            public static double GetAngle(Vector3 v1, Vector3 v2)
            {
                double dirCos = Vector3.Dot(v1, v2) / (v1.Length() * v2.Length());
                return Math.Acos(dirCos);
            }
            

            public static double ConvertDegToRad(double deg)
            {
                return deg * Math.PI / 180;
            }

            public static double ConvertRadToDeg(double rad)
            {
                return rad * 180 / Math.PI;
            }

            public void MoveToOrigin()
            {
                _parent.MoveAbsoluteToPoint(_home, safeMove: true, waitMotion: false);
                //_parent.Z.MoveAbosulte((int)(_home.Z), _parent.FastMove_Z);
                //_parent.Z.WaitMotorStop();
                //_parent.X.MoveAbosulte((int)(_home.X), _parent.FastMove_XY);
                //_parent.Y.MoveAbosulte((int)(_home.Y), _parent.FastMove_XY);
            }

            public void MoveToPoint(int pointNum)
            {
                _parent.MoveAbsoluteToPoint(_points[pointNum], safeMove: true, waitMotion: false);
                //_parent.Z.MoveAbosulte((int)(_points[pointNum].Z), _parent.FastMove_Z);
                //_parent.Z.WaitMotorStop();
                //_parent.X.MoveAbosulte((int)(_points[pointNum].X), _parent.FastMove_XY);
                //_parent.Y.MoveAbosulte((int)(_points[pointNum].Y), _parent.FastMove_XY);
            }
        }
    }
   
}
