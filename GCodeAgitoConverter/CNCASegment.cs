using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Essentium
{

    namespace Converter
    {
        public class CNCASegment : Object
        {
            #region Fields
            public readonly int Type;
            public readonly List<float> Parameters;
            public readonly int Size;
            public readonly string Description;
            public readonly int segmentType;
            public float ExtrusionRatio;

            #endregion

            #region Constructor
            public CNCASegment(int type) 
            {
                Type = type;
                Parameters = new List<float>();
                Size = Parameters.Count;
                uint maskType = 0xFF000000;
                maskType &= (uint)Type;
                maskType >>= 24;
                segmentType = (int)maskType;
                Description = TypeToDescription[(uint)segmentType];
            }

            public CNCASegment(int type, List<float> parameters) 
            {
                Type = type;
                Parameters = parameters;
                Size = Parameters.Count;
                uint maskType = 0xFF000000;
                maskType &= (uint)Type;
                maskType >>= 24;
                segmentType = (int)maskType;
                Description = TypeToDescription[(uint)segmentType];
            }
            #endregion

            #region SupportMethods
            public static int CalculateType(int segmenttype, int[] _involvedAxesList)
            {
                ///type is: 00000001  0000  0001  0010  0011  1111      1111    1111
                ///            type 1      a        b       c        d       none    none    none
                int type = segmenttype << 24;
                //involvedaxeslist.count is "6"
                for (int i = 0; i < _involvedAxesList.Length; ++i)
                {
                    // selectedaxis is 'a', 'b', ..., or 0xf ("1111") if axis isn't participating (unavailable, "none", etc.)
                    int axisint = _involvedAxesList[i];

                    //set the axis bits at the correct position
                    int shiftedaxis = axisint << ((_involvedAxesList.Length - i - 1) * 4);
                    type |= shiftedaxis;
                }
                return type;
            }

            public static int[] GetInvolvedAxes(Gnode gnode)
            {
                int[] involvedAxesList = new int[6];
                for (int i = Constants.X_AXIS; i <= Constants.Z_AXIS; i++)
                    involvedAxesList[i] = gnode.argsDictionary.ContainsKey(Constants.axisCodes[i]) ? i : 0xF;
                for (int i = Constants.E_AXIS; i < 6; i++) // In Agito this axes are never involved
                    involvedAxesList[i] = 0xF;
                return involvedAxesList;
            }
            
            public void AddParameter(float parameter)
            {
                Parameters.Add(parameter);
            }

            public void AddParameter(int parameter)
            {
                Parameters.Add((float)parameter);
            }


            #endregion

            #region SegmentTypeMethods

            internal static CNCASegment GetTypeAndParams(int segmentType, Gnode gnode)
            {
                int[] involvedAxesList = GetInvolvedAxes(gnode);
                int type = CNCASegment.CalculateType(segmentType, involvedAxesList);
                CNCASegment segment = new CNCASegment(type);
                //add the axes-related params, if need. cncview.pushparam is "pushparam"
                for (int i = 0; i < involvedAxesList.Length; i++) //Add Only Axes Parameters
                    if (involvedAxesList[i] != 0xF)
                        segment.AddParameter((int)(gnode.argsDictionary[Constants.axisCodes[i]].value*Constants.CountsPerMM[i]));
                return segment;
            }

            internal static CNCASegment GetConfigVectorParametersSegment()
            {
                int[] involvedAxesList = Enumerable.Repeat(0xF, 6).ToArray();
                int segmentType = 5; //Multiple Write to User Array and Wait Using User Array segment
                int type = CNCASegment.CalculateType(segmentType, involvedAxesList);
                CNCASegment segment = new CNCASegment(type);
                segment.AddParameter(Constants.CNCFeedRateOverride); //Speed Percentage Internal
                segment.AddParameter(Constants.CNCAccel*Constants.CountsPerMM[Constants.X_AXIS]); // Vector Acceleration
                segment.AddParameter(Constants.CNCDecel); // Vector Deceleration
                segment.AddParameter(Constants.CNCJerk);  // Vector Jerk
                return segment;
            }

            internal static CNCASegment GetConfigMaxAxesAccelSegment()
            {
                int[] involvedAxesList = Enumerable.Repeat(0xF, 6).ToArray();
                for(int i = 0; i <= Constants.Z_AXIS; i++)
                {
                    involvedAxesList[i] = i;
                }
                int segmentType = 16; //Multiple Write to User Array and Wait Using User Array segment
                int type = CNCASegment.CalculateType(segmentType, involvedAxesList);
                CNCASegment segment = new CNCASegment(type);
                segment.AddParameter(Constants.MaxAxisAccel[Constants.X_AXIS] * Constants.CountsPerMM[Constants.X_AXIS]); //Max accel in counts/s2
                segment.AddParameter(Constants.MaxAxisAccel[Constants.Y_AXIS] * Constants.CountsPerMM[Constants.Y_AXIS]); //Max accel in counts/s2
                segment.AddParameter(Constants.MaxAxisAccel[Constants.Z_AXIS] * Constants.CountsPerMM[Constants.Z_AXIS]); //Max accel in counts/s2
                return segment;
            }
            
            internal static CNCASegment GetConfigAutoCornerSegment(Constants.Corner corner)
            {
                int[] involvedAxesList = Enumerable.Repeat(0xF, 6).ToArray();
                int segmentType = 6; //Multiple Write to User Array and Wait Using User Array segment
                int type = CNCASegment.CalculateType(segmentType, involvedAxesList);
                CNCASegment segment = new CNCASegment(type);
                segment.AddParameter(corner.Type); 
                segment.AddParameter(corner.RadiusMethod); 
                segment.AddParameter(corner.RadiusOrError); 
                segment.AddParameter(corner.AxisAcceleration);
                segment.AddParameter(corner.MinimalAngleForCorner);
                segment.AddParameter(corner.AxisAccelerationLimitType);
                return segment;
            }
            
            internal static CNCASegment GetConfigESyncSegment() //Automatic Start after all CNC motions, use at beginning of program;
            {
                int[] involvedAxesList = Enumerable.Repeat(0xF, 6).ToArray();
                int segmentType = 18; //Multiple Write to User Array and Wait Using User Array segment
                int type = CNCASegment.CalculateType(segmentType, involvedAxesList);
                CNCASegment segment = new CNCASegment(type);
                segment.AddParameter(0); // Select GenData
                segment.AddParameter(0); // Select Axis, Used only for UserParam
                segment.AddParameter(100); //Index Value for UserProgram E Sync modes
                // GenData[100] = E Relative Motion
                segment.AddParameter(0);
                // GenData[101] Speed in counts/s
                segment.AddParameter(0);
                // GenData[102] Jog SyncMode = 1 on CNC
                segment.AddParameter(1);
                // GenData[103] ExtruderMotionMode = 2 for Sync Mode
                segment.AddParameter(2);
                // TriggerIndex
                segment.AddParameter(103);
                // TriggerType
                segment.AddParameter((int)Constants.TriggerType.EqualTo);
                // Trigger Value
                segment.AddParameter(-1);
                return segment;
            }

            public static CNCASegment GetAutoCornerSegment()
            {
                int[] involvedAxesList = Enumerable.Repeat(0xF, 6).ToArray();
                involvedAxesList[0] = 0;
                involvedAxesList[1] = 1;
                int segmentType = 14; //Multiple Write to User Array and Wait Using User Array segment
                int type = CNCASegment.CalculateType(segmentType, involvedAxesList);
                CNCASegment segment = new CNCASegment(type);
                for(int i =0; i<10;i++)  // Add 10 dummy parameters
                    segment.AddParameter(0);
                return segment;
            }
            
            internal static CNCASegment GetOnlyESegment(Gnode currentGnode, Gnode prevGnode)
            {
                int[] involvedAxesList = Enumerable.Repeat(0xF, 6).ToArray();
                int segmentType = 18; //Multiple Write to User Array and Wait Using User Array segment
                int type = CNCASegment.CalculateType(segmentType, involvedAxesList);
                CNCASegment segment = new CNCASegment(type);
                segment.AddParameter(0); // Select GenData
                segment.AddParameter(0); // Axis Selection, not used by GenData
                segment.AddParameter(100); //Index Value for UserProgram E Sync modes
                // GenData[100] = E Relative Motion
                segment.AddParameter((currentGnode.destination[Constants.E_AXIS] - prevGnode.destination[Constants.E_AXIS])*Constants.CountsPerMM[Constants.E_AXIS]);
                // GenData[101] Speed in counts/s
                segment.AddParameter(currentGnode.Feedrate * Constants.CountsPerMM[Constants.E_AXIS]);
                // GenData[102] Jog SyncMode = 1 on CNC
                segment.AddParameter(1);
                // GenData[103] ExtruderMotionMode = 1 for PTP relative
                segment.AddParameter(1);
                // TriggerIndex
                segment.AddParameter(103);
                // TriggerType
                segment.AddParameter((int)Constants.TriggerType.EqualTo);
                // Trigger Value
                segment.AddParameter(-1);
                return segment;
            }


            internal static CNCASegment GetUpdateESyncSegment(float newExtrusionRatio)
            {
                int[] involvedAxesList = Enumerable.Repeat(0xF, 6).ToArray();
                int segmentType = 9; //Single Write to User Array 
                int type = CNCASegment.CalculateType(segmentType, involvedAxesList);
                CNCASegment segment = new CNCASegment(type);
                segment.AddParameter(0);  //Select GenData
                segment.AddParameter(120); //Select GenData[120]
                segment.AddParameter(newExtrusionRatio*(Constants.CountsPerMM[Constants.E_AXIS]/ Constants.CountsPerMM[Constants.X_AXIS])); // E_Delta/XYDelta
                return segment;
            }


            internal static List<CNCASegment> GetG92Segment(Gnode gnode)
            {
                List<CNCASegment> subListCNCASegments =  new List<CNCASegment>();

                int[] involvedAxesList = GetInvolvedAxes(gnode);
                if(involvedAxesList.Any(x => x != 0xF))
                {
                    int segmentType = 13; //Set(Assign) Positions Segments
                    int type = CNCASegment.CalculateType(segmentType, involvedAxesList);
                    CNCASegment segment = new CNCASegment(type);
                    for (int i = 0; i < involvedAxesList.Length; i++) //Add Only Axes Parameters
                        if (involvedAxesList[i] != 0xF)
                            segment.AddParameter((int)(gnode.argsDictionary[Constants.axisCodes[i]].value*Constants.CountsPerMM[i]));
                    subListCNCASegments.Add(segment);
                }
                // Check if E axis is involved
                if (gnode.argsDictionary.ContainsKey(Constants.axisCodes[Constants.E_AXIS]))
                {
                    involvedAxesList = Enumerable.Repeat(0xF, 6).ToArray();
                    int segmentType = 18; //Multiple Write to User Array and Wait Using User Array segment
                    int type = CNCASegment.CalculateType(segmentType, involvedAxesList);
                    CNCASegment segment = new CNCASegment(type);
                    segment.AddParameter(0); //Select GenData == 0 or UserParam == 1
                    segment.AddParameter(0); //Axis identification
                    segment.AddParameter(100); // Index Value GenData[100]
                    segment.AddParameter(gnode.destination[Constants.E_AXIS] * Constants.CountsPerMM[Constants.E_AXIS]); //GenData[100] = E Relative Motion
                    // GenData[101] Speed in counts/s
                    segment.AddParameter(0);
                    // GenData[102] Jog SyncMode = 1 on CNC
                    segment.AddParameter(1);
                    // GenData[103] ExtruderMotionMode = 1 for PTP relative
                    segment.AddParameter(4);
                    // TriggerIndex
                    segment.AddParameter(103);
                    // TriggerType
                    segment.AddParameter((int)Constants.TriggerType.EqualTo);
                    // Trigger Value
                    segment.AddParameter(-1);
                    subListCNCASegments.Add(segment);
                }
                
                return subListCNCASegments;
            }


            internal static CNCASegment GetSetTempSegment(Gnode gnode)
            {
                int segmentType = 0;
                int[] involvedAxesList = Enumerable.Repeat(0xF, 6).ToArray();
                switch(gnode.code)
                {
                    case 104:
                        segmentType = 17; //Multiple Write to User Array
                        break;
                    case 109:
                        segmentType = 18; //Multiple Write to User Array and Wait Using User Array segment
                        break;
                    default:
                        throw new Exception($"Missing Implementation of Mcode: {gnode.code}");
                }
                    
                int type = CNCASegment.CalculateType(segmentType, involvedAxesList);
                CNCASegment segment = new CNCASegment(type);
                segment.AddParameter(0); //Select GenData == 0 or UserParam == 1
                segment.AddParameter(0); //Axis identification, only used for UserParam
                segment.AddParameter(200); // Index Value GenData[200]
                // GenData[200] = Not Used
                segment.AddParameter(0); 
                // GenData[201] Temp Ref in Celsius
                segment.AddParameter(gnode.argsDictionary['S'].value);
                // GenData[202] Not Used, maybe in future for tool
                segment.AddParameter(1);
                // GenData[203] Send MCommand in case is needed
                segment.AddParameter(gnode.code);
                if(gnode.code == 109)
                {
                    // TriggerIndex
                    segment.AddParameter(203);
                    // TriggerType
                    segment.AddParameter((int)Constants.TriggerType.EqualTo);
                    // Trigger Value
                    segment.AddParameter(-1); //At Temp == -1
                }
                return segment;
            }

            internal static CNCASegment GetSetParameterSegment(Gnode gnode)
            {
                int[] involvedAxesList = Enumerable.Repeat(0xF, 6).ToArray();
                int segmentType = 9; //Single Write to User Array 
                int type = CNCASegment.CalculateType(segmentType, involvedAxesList);
                CNCASegment segment = new CNCASegment(type);
                segment.AddParameter(0);  //Select GenData
                segment.AddParameter(900); //Select GenData[120]
                segment.AddParameter(gnode.argsDictionary['K'].value); // E_Delta/XYDelta
                return segment;
            }
            #endregion

                #region ExtraMethods
            private static Dictionary<uint, string> TypeToDescription = new Dictionary<uint, string>
                {
                    {1, "Linear motion"},
                    {2, "ARC motion"},
                    {3, "Helix motion"},
                    {4, "Delay"},
                    {5, "Set vector parameters"},
                    {6, "Set corner parameters"},
                    {7, "Set initial positions"},
                    {8, "Write to Discrete Outputs"},
                    {9, "Write to GenData[] or UserParam[]"},
                    {10, "Set Relative/Absolute mode"},
                    {11, "Set tool coordinate offset"},
                    {12, "Wait using User Array segment"},
                    {13, "Set(Assign) Positions"},
                    {14, "Automatic Corner Motion"},
                    {15, "Set max velocity jump parameters"},
                    {16, "Set max accelerations"},
                    {17, "Multiple write to UserArray"},
                    {18, "Multiple write to User Array and Wait" }
                };


            #endregion

        }

    }
}

