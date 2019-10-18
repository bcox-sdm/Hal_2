using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium
{
    namespace Control
    {
        public class HSE_Slave : Controller
        {
            #region FIELDS
            private const int ACTIVE_AXES = (int)AxisMask.A | (int)AxisMask.B;  //| (int)AxisMask.D;
            #endregion FIELDS

            #region CONSTRUCTOR
            public HSE_Slave(AAControllerType type_val, int Ip_Address_val, int activeAxes = ACTIVE_AXES) : base(type_val, Ip_Address_val, activeAxes)
            {

            }
            #endregion CONSTRUCTOR

            #region PARAMETERS
            public double Z2_Offset
            {
                /// Units in um
                get
                {
                    AAComm.Services.AACommEventArgs response = this.SendMessage(SlaveRegisters["Z2_OffsetRef"]);
                    return Convert.ToDouble(response.MsgReceived);
                }
                set
                {
                    this.SendMessage($"{SlaveRegisters["Z2_OffsetRef"]}, {(int)(value)}");
                }
            }

            public double Z3_Offset
            {
                /// Units in um
                get
                {
                    AAComm.Services.AACommEventArgs response = this.SendMessage(SlaveRegisters["Z3_OffsetRef"]);
                    return Convert.ToDouble(response.MsgReceived);
                }
                set
                {
                    this.SendMessage($"{SlaveRegisters["Z3_OffsetRef"]}, {(int)(value)}");
                }
            }

            #endregion PARAMETERS

            #region METHODS
            public AAComm.Shared.ConnectResult Connect(int attempts = 10) //Hiding connect from controller class
            {
                return base.Connect(attempts, "Slave");
            }
            public int AxesValid()
            {
                AAComm.Services.AACommEventArgs response = this.SendMessage(SlaveRegisters["AxesValid"]);
                return Convert.ToInt32(response.MsgReceived);
            }

            public bool SyncAxes
            {
                set
                {
                    base.SendMessage(SlaveRegisters["SyncAxes"] + $"= {Convert.ToInt32(value)}");
                }
            }
            public void ResetAxes()
            {
                int axesValid = 0;
                while (axesValid == 0)
                {
                    this.SendMessage(SlaveRegisters["AxesReset"] + "= 1");
                    axesValid = this.AxesValid();
                }
            }

            public void HomeAxes()
            {
                int axesValid = 0;
                while (axesValid == 0)
                {
                    this.SendMessage(SlaveRegisters["HomeAxes"] + "= 1");
                    axesValid = this.AxesValid();
                }
            }
            #endregion METHODS

            #region RENAME_AXES
            public Axis Z2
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

            public Axis Z3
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

            public Axis H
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
            #endregion RENAME_AXES

            #region REGISTERS
            private static readonly Dictionary<String, String> SlaveRegisters = new Dictionary<String, String>()
            {
                // 1-99     Variables used in both controllers
                {"AxesValid",           "AGenData[001]"},
                {"AxesReset",           "AGenData[002]"},
                // 100-199
                // 200-299
                // 300-399 RS232 Communications Hozzle
                {"TempRef_H1",                 "AGenData[300]"},
                {"TempRef_H2",                 "AGenData[301]"},
                // 400-499
                // 500-599 Tunning and Tests
                {"SquareInput_H1",                 "AGenData[500]"},  //Enable with 1282
                // 600-699
                // 700-799 ECAM table
                //
                // 800-899  Controller type specific (Master or Slave)
                {"SyncAxes",            "AGenData[800]"},
                {"HomeAxes",            "AGenData[801]"},
                // 900-1000 Auxiliary variables for embedded program, avoid using
            
                // AUserParam
                {"Z2_Offset",             "AUserParam[001]"},
                {"Z2_OffsetRef",          "AUserParam[002]"},
                // BUserParam
                {"Z3_Offset",             "BUserParam[001]"},
                {"Z3_OffsetRef",          "BUserParam[002]"},
                // CUserParam Hozzle 1
                {"Temp_H1",                    "CUserParam[001]"},
                {"TempErr_H1",                 "CUserParam[002]"},
                {"TempIntegral_H1",            "CUserParam[003]"},
                {"TempDiff_H1",                "CUserParam[004]"},
                {"TempKP_H1",                  "CUserParam[005]"},
                {"TempKI_H1",                  "CUserParam[006]"},
                {"TempKD_H1",                  "CUserParam[007]"},
                {"TempPIDOut_H1",              "CUserParam[008]"},
                {"TempErrPrev_H1",             "CUserParam[009]"},
                // CUserParam Hozzle 2
                {"Temp_H2",                    "CUserParam[021]"},
                {"TempErr_H2",                 "CUserParam[022]"},
                {"TempIntegral_H2",            "CUserParam[023]"},
                {"TempDiff_H2",                "CUserParam[024]"},
                {"TempKP_H2",                  "CUserParam[025]"},
                {"TempKI_H2",                  "CUserParam[026]"},
                {"TempKD_H2",                  "CUserParam[027]"},
                {"TempPIDOut_H2",              "CUserParam[028]"},
                {"TempErrPrev_H2",             "CUserParam[029]"},
                // DUserParam

                // EUserParam

                // FUserParam
            };
            #endregion
        }
    }
}
