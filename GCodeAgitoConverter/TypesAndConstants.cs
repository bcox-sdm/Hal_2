using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium.Converter
{
    
    public static class Constants
    {   //static bool[] 
        public const int EXTRUDERS = 1; // idx 2
        public const int X_AXIS = 0, Y_AXIS = 1, Z_AXIS = 2, E_AXIS = 3;
        public static readonly char[] axisCodes = new char[]{ 'X', 'Y', 'Z', 'E' };
        //TODO change to configuration file
        public static float[] CountsPerMM = new float[] { 1000, 1000, 2000, 116.71607f, 0, 0 }; // Counts per MM
        public enum TriggerType {None , GreaterThan , EqualTo, NotEqualTo, SmallerThan, RisingEdge, FallingEdge, Reserved, IgnoreTrigger }
        public const int CNCAccel = 10000, CNCDecel = 10000; //mm/s2
        public const int CNCFeedRateOverride = 100; //%
        public const int CNCJerk = 0; //Currently not used
        public static int[] MaxAxisAccel = new int[] { 10000, 10000, 1200 }; //Units in mm/s2
       
        public class Corner
        {
            public int Type = 1;
            public int RadiusMethod = 0;
            public int RadiusOrError = 1000;
            public int AxisAcceleration = 0;
            public int MinimalAngleForCorner = 5;
            public int AxisAccelerationLimitType = 0;

            public Corner()
            { }
            public Corner(int type, int radiusMethod, int radiusOrError, int AxisAcceleration, int minimalAngleForCorner,int axisAccelLimitType)
            {
                Type = type;
                RadiusMethod = Type == 1 ? radiusMethod : 0; // 0 for radius Corner, 1 for maximal error
                RadiusOrError = Type == 1 ? radiusOrError : 0; // 0 if Continuous acceleration, >0 for Arc method
                this.AxisAcceleration = Type == 1 ? AxisAcceleration : 0; // Maximal acceleration for all Axis
                MinimalAngleForCorner = minimalAngleForCorner;
                AxisAccelerationLimitType = axisAccelLimitType;
            }
        }
            
    
        


    }

    #region Enums
    public enum AxisEnum { X, Y, Z, E };
    public enum LinearUnit{LINEARUNIT_MM,LINEARUNIT_INCH}
    public enum TempUnit{TEMPUNIT_C,TEMPUNIT_K,TEMPUNIT_F}
    #endregion Enums

}
