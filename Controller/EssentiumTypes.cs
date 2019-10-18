using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AAComm;
using System.ComponentModel;

namespace Essentium
{
    namespace Control
    {
        // Map our language to wrap Agito
        //Members

        public enum AAControllerType { AG300 = 5, Ci_Master = AAComm.Services.ControllerIdentityContainer.CiMasterId }; //controller type. , etc. (refer to product documentation)
        public enum MotionModeType { Jog = 0, PTP = 1, PTP_REP = 2, Pulse_Dir = 3, Pulse_Ind = 4, Gear_Dir = 5, Gear_Ind = 6, ECAM_Dir = 7, ECAM_IND = 8, FIFO = 9, CNC = 11 };
        public enum OperationModeType { Current = 1, Velocity = 2, Position = 3 };
        public enum AxisId { A = 'A', B = 'B', C = 'C', D = 'D' };
        public enum AxisMask {[Description("A")]A = 1,
            [Description("B")] B = 2,
            [Description("C")] C = 4,
            [Description("D")] D = 8,
            [Description("E")] E = 16,
            [Description("F")] F = 32,
            [Description("G")] G = 64 }; //Convert Axis List
        public enum GroupMask { All = 511, GenStat = 1, MotorStat = 2, ProgStat = 4, CncStat = 8, CiStat = 16, PwrStat = 32, RefStat = 64, EvntStat = 128, UsrParam = 256 };
        public enum JerkType { No_Jerk = 0, us122 = 1, us244 = 2, us488 = 3, us976 = 4, us1952 = 5, us3904 = 6, us7808 = 7, us15616 = 8, us31232 = 9 };
        public enum SeverityType { Warning, Low, Medium, High, Critical };
        /*public struct MotionStatType   Code is a bit mask of 9 different options MotionStatInterpreter is not good
        {
            public int code;
            public string description;

        }*/
        public struct MotionParamsType
        {
            public int accel, decel, emrgDecel, speed;
            public JerkType jerk;
        }
        public enum HeaterId { Hozzle1, Hozzle2, Bed, Chamber};
    }
}
