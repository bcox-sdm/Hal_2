using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;
using Essentium.Converter;

namespace Essentium
{
    namespace Control
    {
        public class HSE_Master : Controller
        {

            #region FIELDS
            private const int ACTIVE_AXES = (int)AxisMask.A | (int)AxisMask.B | (int)AxisMask.C | (int)AxisMask.D;

            public MotionParamsType FastMove_XY = new MotionParamsType();
            public MotionParamsType FastMove_Z = new MotionParamsType();
            public BedLeveler BedLeveler;
            public Vector2 homeToZ1Distance, Z2ToZ1Distance, Z3ToZ1Distance;
            private Vector3 _homeValues;
            #endregion FIELDS

            #region CONSTRUCTOR
            public HSE_Master(AAControllerType type_val, int Ip_Address_val, int activeAxes = ACTIVE_AXES) : base(type_val, Ip_Address_val, activeAxes)
            {
                int activeCNCAxes = (int)AxisMask.A | (int)AxisMask.B | (int)AxisMask.C;
                this.CNC_DeclareAxes(activeCNCAxes);
                JogXYDistance = 50000;
                JogZDistance = 50000;
                JogEDistance = 10000;

                // Motor configuration values
                FastMove_XY.accel = FastMove_XY.decel = FastMove_XY.emrgDecel = 5000000; //10 000 mm/s2
                FastMove_XY.speed = 100000; //100 mm/s
                FastMove_Z.accel = FastMove_Z.decel = FastMove_Z.emrgDecel = 200000; // 500 mm/s2
                FastMove_Z.speed = 20000; //25 mm/s

                // Machine configuration values
                _homeValues = new Vector3(0, 0, 613000); // in um  //TODO change to read from configuration file
                homeToZ1Distance = new Vector2(409810, 158000); // in um //TODO change to read from configuration file 
                Z2ToZ1Distance = new Vector2(610000, 1001000); // in um //TODO change to read from configuration file 
                Z3ToZ1Distance = new Vector2(1200000, 0); // in um //TODO change to read from configuration file 

                //TODO hide master and slave, add them as private members, access all axis from here;

            }
            #endregion

            #region RENAMING_AXES
            public Axis X
            {
                get
                {
                    return base.A;
                }
                set
                {
                    base.A = value;
                }
            }

            public Axis Y
            {
                get
                {
                    return base.B;
                }
                set
                {
                    base.B = value;
                }
            }

            public Axis Z
            {
                get
                {
                    return base.C;
                }
                set
                {
                    base.C = value;
                }
            }

            public Axis E
            {
                get
                {
                    return base.D;
                }
                set
                {
                    base.D = value;
                }
            }

            #endregion RENAMING_AXES

            #region PARAMETERS
            public int JogXYDistance {/// given in user-units (um)
                get; set; }
            public int JogZDistance {/// given in user-units (um)
                get; set; }
            public int JogEDistance {/// given in user-units (um)
                get; set; }
            #endregion

            #region METHODS
            public AAComm.Shared.ConnectResult Connect(int attempts = 10) //Hiding connect from controller class
            {
                return base.Connect(attempts, "Master");
            }

            public void ResetAxes()
            {
                this.KillAll();
                this.AllMotorOn();
            }

            public int AxesValid()
            {
                AAComm.Services.AACommEventArgs response = this.SendMessage(MasterRegisters["AxesValid"]);
                return Convert.ToInt32(response.MsgReceived);
            }

            public void SetTemp(float temp, HeaterId heaterId)
            {
                /// Method to set temperature to peripherals
                /// temp: Temperature units in Celsius
                /// HeaterId = MotionKernel.HeaterID enum {Hozzle1, Hozzle2, Bed, Chamber}
                /// 
                int intTemp = new int();
                switch (heaterId)
                {
                    case HeaterId.Bed:
                        // Send Data to MODBUS
                        break;
                    case HeaterId.Chamber:
                        // Send temp to MODBUS
                        break;
                    case HeaterId.Hozzle1:
                        intTemp = Convert.ToInt32(temp * 1000);
                        // Load data to buffer
                        this.SendMessage(MasterRegisters["TXBuffer"] + $"= {temp}");
                        // Send Serial Data
                        this.SerialSend(300, 300); //(ToRegister, fromRegister)
                        break;
                    case HeaterId.Hozzle2:
                        intTemp = Convert.ToInt32(temp * 1000);
                        // Load data to buffer
                        this.SendMessage(MasterRegisters["TXBuffer"] + $"= {temp}");
                        // Send Serial Data
                        this.SerialSend(301, 300); //(ToRegister, fromRegister)
                        break;
                }
            }

            public void MoveAbsoluteToPoint(Vector3 point, bool safeMove, bool waitMotion)
            {
                /// Move Absolute to Point (x,y,z)um
                /// safeMove = true, move first Z and later XY
                /// safeMove = false, move all axis at the same time
                /// waitMotion = true, routine will cycle until motion is completed
                if (safeMove)
                {
                    Z.MoveAbosulte((int)(point.Z), FastMove_Z);
                    this.Z.WaitMotorStop();
                    X.MoveAbosulte((int)(point.X), FastMove_XY);
                    Y.MoveAbosulte((int)(point.Y), FastMove_XY);
                }
                else
                {
                    X.MoveAbosulte((int)(point.X), FastMove_XY);
                    Y.MoveAbosulte((int)(point.Y), FastMove_XY);
                    Z.MoveAbosulte((int)(point.Z), FastMove_Z);
                }
                if (waitMotion)
                {
                    int[] MotorStop = AllCheckStop();
                    while (MotorStop.All(x => x != default(int))) { };
                }
            }
            
            public float ReadTemperature(HeaterId heater)
            {
                float temp = -1;
                switch(heater)
                {
                    case HeaterId.Bed:
                        temp = -1; //Not available
                        break;
                    case HeaterId.Chamber:
                        temp = -1; //Not available
                        break;
                    case HeaterId.Hozzle1:
                        Response = this.SendMessage(MasterRegisters["H1_Temp"]); ;
                        temp = (float)(Convert.ToInt32(Response.MsgReceived))/1000;

                        break;
                    case HeaterId.Hozzle2:
                        temp = -1; //Not available
                        break;
                }
                return temp;
            }
            
            #endregion METHODS

            #region CNC_METHODS

            public void CNC_pushSingleSegment(CNCASegment segment)
            {
                /* // Is possible that needs to change to CNCAPushSegment
                 string strSegment = $"ACNCAPushSeg {segment.Type}";
                 foreach (int parameter in segment.Parameters)
                 {
                     strSegment += $",{parameter}";
                 }
                 this.SendMessage(strSegment);
                 */
                string strSegments = $"ACNCAPushType,{segment.Type};";
                foreach (int parameter in segment.Parameters)
                {
                    strSegments += $"ACNCAPushParam,{parameter};";
                }
                this.SendMessage(strSegments, AAComm.Shared.MessageType.BulkMessage);
            }

            public void CNC_pushMultipleSegment(List<CNCASegment> segments)
            {
                //Using bulk message
               string strSegments = "";
               foreach (CNCASegment segment in segments)
               {
                   strSegments += $"ACNCAPushType,{segment.Type};";
                   foreach (int parameter in segment.Parameters)
                   {
                       strSegments += $"ACNCAPushParam,{parameter};";
                   }
               }
               this.SendMessage(strSegments, AAComm.Shared.MessageType.BulkMessage);

                //Using BMC: only works from terminal
                /*
                string strSegments = $"BMC:";
                foreach (CNCASegment segment in segments)
                {
                    strSegments += $"{segment.Type}";
                    foreach (int parameter in segment.Parameters)
                    {
                        strSegments += $",{parameter}";
                    }
                    strSegments += ";";
                }
                this.SendMessage(strSegments);
                */
                
                 
                // Using single message, INEFFICIENT but working
                /*foreach (CNCASegment segment in segments)
                {
                    CNC_pushSingleSegment(segment);
                }*/
                
            }

            public void CNC_PushInitialPositions()
            {
                int[] involvedAxes = new int[7];
                for (int i = 0; i<= Constants.Z_AXIS; i++)
                {
                    involvedAxes[i] = i;
                }
                for (int i = Constants.E_AXIS; i < 6; i++) // In Agito this axes are never involved
                    involvedAxes[i] = 0xF;
                int type = CNCASegment.CalculateType(7, involvedAxes);
                List<float> parameters = new List<float> {this.X.Pos, this.Y.Pos, this.Z.Pos };
                CNCASegment segment = new CNCASegment(type, parameters);
            }

            #endregion CNC_METHODS
            

            #region REGISTERS_MAPPING
            //Agito MAS01 GenData mapping
            private static readonly Dictionary<String, String> MasterRegisters = new Dictionary<String, String>()
            {
                // GenData
                // 1-99     Variables used in both controllers
                {"AxesValid",           "AGenData[001]"},
                {"AxesReset",           "AGenData[002]"},
                // 100-199
                {"ERelTrgt",            "AGenData[100]"},
                {"ESpeed",              "AGenData[101]"},
                // Avoid 102
                {"ExtruderMotionMode",  "AGenData[103]"}, // PTP=1, CustomFunction = 2, Disable = 3 ; Done = -1
                {"E_c_ratio",           "AGenData[120]"},    
                
                // 200-299
                //Avoid 200
                {"H1_TempRef",          "AGenData[201]"},
                //Avoid 202
                {"H1_AtTemp",           "AGenData[203]"},
                {"H1_TXBuffer",         "AGenData[204]"},
                {"H1_LastTempRef",      "AGenData[205]"},
                {"H1_Temp",             "AGenData[206]"},
                // 300-399
                {"TXBuffer",            "AGenData[300]"},
                // 400-499    
                // 500-599
                {"DebugVar1",           "AGenData[500]"},
                // 600-699
                // 700-799
                // 800-899  Controller type specific (Master or Slave)
                // 900-1000 Auxiliary variables
                {"K_Value",             "AGenData[900]"},
                {"PrevCNCVel",          "AGenData[901]"}

                // AUserParam

                // BUserParam

                // CUserParam

                // DUserParam

                // EUserParam

                // FUserParam
            };
            #endregion REGISTERS_MAPPING


        }
    }
   
}
