using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Enum;

namespace Essentium3d.Agito.Segments.ConsoleTester
{
    class Program
    {
        static void Main(string[] args)
        {
            float xyDen = 10000, xyNum = 1;
            float zDen = 10000, zNum = 5;
            float eDen = 10000, eNum = 85.678f;
            StringBuilder sb = new StringBuilder();

            // Assumptions from XML
            sb.AppendLine("// Assumed XML values");
            sb.AppendLine($"// X, Y Numerator {xyNum}");
            sb.AppendLine($"// X, Y Denominator {xyDen}");

            sb.AppendLine($"// Z Numerator {zNum}");
            sb.AppendLine($"// Z Denominator {zDen}");


            sb.AppendLine($"// E Numerator {eNum}");
            sb.AppendLine($"// E Denominator {eDen}");

            sb.AppendLine("// Initial Configuration");
            //
            sb.AppendLine("// Type 5: Set Vector Parameters");
            sb.AppendLine("// SpeedPercentage = 100");
            sb.AppendLine("// vectorAccel = 10,000 mm/s^2 == 10,000,000 counts/s^2");
            sb.AppendLine("// vectorDecel = 10,000 mm/s^2 == 10,000,000 counts/s^2");
            sb.AppendLine("// vectorJerk = 55,000 mm/s^2 == 55,000,000 counts/s^2");
            var segment = CNCSegmentTypes.Get_T5_SetVectorParameter(100, 10000000, 10000000, 55000000);
            sb.AppendLine(segment.ToUserProgram());
            //
            sb.AppendLine("// Type 6: Corner Parameters");
            sb.AppendLine("// Default Values on CNCInit");
            segment = CNCSegmentTypes.Get_T6_SetCornerParameter(CornerType.ARC, 0, 1, 0, 5, 0);
            sb.AppendLine(segment.ToUserProgram());
            //
            sb.AppendLine("// Type 15: Maximal Jump Parameters");
            sb.AppendLine("// involved Axes: X Y");
            sb.AppendLine("// VelocityJumpMode.Ignore == 0");
            sb.AppendLine("// maxVel = 15mm/s == 15000 counts/s");
            var involvedAxis = new List<CNCAxisId>(){CNCAxisId.A, CNCAxisId.B};
            segment = CNCSegmentTypes.Get_T15_SetMaximalVelocityJumpParameters(involvedAxis, new int[] {15000, 15000},
                VelocityJumpMode.Ignore);
            sb.AppendLine(segment.ToUserProgram());

            //
            sb.AppendLine("// Type 16: Axes Maximal Acceleration");
            sb.AppendLine("// involved Axes: X Y Z");
            sb.AppendLine("// X_Accel = 10,000 mm/s^2 == 10,000,000 counts/s^2");
            sb.AppendLine("// Y_Accel  = 10,000 mm/s^2 == 10,000,000 counts/s^2");
            sb.AppendLine("// Z_Accel  = 250 mm/s^2 == 250,000 counts/s^2");
            involvedAxis = new List<CNCAxisId>() { CNCAxisId.A, CNCAxisId.B, CNCAxisId.C };
            segment = CNCSegmentTypes.Get_T16_SetAxesMaximalAcceleration(involvedAxis,
                new int[] {10000000, 10000000, 250000});
            sb.AppendLine(segment.ToUserProgram());

            // G92 E0
            sb.AppendLine("//G92 E0");
            var arrayType = ArrayType.GenData;
            var startIndex = 100;
            int[] values = new[] { 0, 0, 1, (int)ExtruderMotionModeType.SET_POSITION };
            segment = CNCSegmentTypes.Get_T18_MultipleWriteToArrayAndWait(
                arrayType,
                startIndex,
                values,
                103,
                TriggerType.EqualTo,
                (int)ExtruderMotionModeType.STANDBY);
            sb.AppendLine(segment.ToUserProgram());


            // G28 X0 Y0
            sb.AppendLine("// G28 X0 Y0");
            sb.AppendLine("// HardCode Speed = 100000 counts/s");
            sb.AppendLine("// HardCode EndSpeed = 0 counts/s");
            involvedAxis = new List<CNCAxisId>() { CNCAxisId.A, CNCAxisId.B};
            segment = CNCSegmentTypes.Get_T1_LinearMotion(involvedAxis, new int[] { 0, 0 }, 100000, 0);
            sb.AppendLine(segment.ToUserProgram());

            // G1 Z10.000 F500
            sb.AppendLine("// G1 Z10.000 F500");
            sb.AppendLine("// HardCode EndSpeed = 0 counts/s");
            involvedAxis = new List<CNCAxisId>() { CNCAxisId.C };
            segment = CNCSegmentTypes.Get_T1_LinearMotion(involvedAxis, new int[] {(int)(10.0 * zDen / zNum)  }, (int)((500/60) * zDen / zNum), 0);
            sb.AppendLine(segment.ToUserProgram());

            // G1 Z0.35 F180
            sb.AppendLine("// G1 Z0.350 F180");
            involvedAxis = new List<CNCAxisId>() { CNCAxisId.C };
            segment = CNCSegmentTypes.Get_T1_LinearMotion(involvedAxis, new int[] { (int)(0.35 * zDen / zNum) }, (int)((180/60) * zDen / zNum), 0);
            sb.AppendLine(segment.ToUserProgram());

            //M109 S25
            sb.AppendLine("// M109 S25");
            values = new int[]{0,25 * 1000, 0, 1};
            segment = CNCSegmentTypes.Get_T18_MultipleWriteToArrayAndWait(
                ArrayType.GenData,
                200,
                values,
                203,
                TriggerType.EqualTo,
                0);
            sb.AppendLine(segment.ToUserProgram());

            //G1 E-20 F12000
            sb.AppendLine("// G1 E-20 F12000");
            values = new[] {-20 * 1000, (int) 12000 * 1000 / 60, 1,(int)ExtruderMotionModeType.PTP};
            segment = CNCSegmentTypes.Get_T18_MultipleWriteToArrayAndWait(
                ArrayType.GenData,
                100,
                values,
                103,
                TriggerType.EqualTo,
                (int) ExtruderMotionModeType.STANDBY);
            sb.AppendLine(segment.ToUserProgram());

            //G1 E100 F12000
            sb.AppendLine("// G1 E100 F1194");
            values = new[] { 100 * 1000, (int)1194 * 1000 / 60, 1, (int)ExtruderMotionModeType.PTP };
            segment = CNCSegmentTypes.Get_T18_MultipleWriteToArrayAndWait(
                ArrayType.GenData,
                100,
                values,
                103,
                TriggerType.EqualTo,
                (int)ExtruderMotionModeType.STANDBY);
            sb.AppendLine(segment.ToUserProgram());

            // G92 E0
            sb.AppendLine("//G92 E0");
            arrayType = ArrayType.GenData;
            startIndex = 100;
            values = new[] { 0, 0, 1, (int)ExtruderMotionModeType.SET_POSITION };
            segment = CNCSegmentTypes.Get_T18_MultipleWriteToArrayAndWait(
                arrayType,
                startIndex,
                values,
                103,
                TriggerType.EqualTo,
                (int)ExtruderMotionModeType.STANDBY);
            sb.AppendLine(segment.ToUserProgram());

            // M104 S100
            sb.AppendLine("// M104 S100");
            segment = CNCSegmentTypes.Get_T9_WriteToUserArray(ArrayType.GenData,
                201,
                100 * 1000);
            sb.AppendLine(segment.ToUserProgram());

            // G1 Z0.28 F180
            sb.AppendLine("// G1 Z0.28 F180");
            involvedAxis = new List<CNCAxisId>() { CNCAxisId.C };
            segment = CNCSegmentTypes.Get_T1_LinearMotion(involvedAxis,
                new int[] { (int)(0.28 * zDen / zNum) },
                (int)((180/60) * zDen / zNum), 0);
            sb.AppendLine(segment.ToUserProgram());

            // G1 X100 Y100 F27000
            sb.AppendLine("// G1 X100 Y100 F27000");
            involvedAxis = new List<CNCAxisId>() { CNCAxisId.A, CNCAxisId.B };
            segment = CNCSegmentTypes.Get_T1_LinearMotion(involvedAxis,
                new int[] { (int)(100 * xyDen / xyNum), (int)(100 * xyDen / xyNum) },
                (int)((27000/60) * xyDen / xyNum), 0);
            sb.AppendLine(segment.ToUserProgram());

            // New Eratio
            sb.AppendLine("// Update ERatio = 0.04");
            segment = CNCSegmentTypes.Get_T9_WriteToUserArray(
                ArrayType.GenData,
                120,
                (int)(0.04 * 100000));
            sb.AppendLine(segment.ToUserProgram());

            // G1 X200 Y100 E4 F9000
            sb.AppendLine("// G1 X200 Y100 E4 F9000");
            involvedAxis = new List<CNCAxisId>() { CNCAxisId.A, CNCAxisId.B };
            segment = CNCSegmentTypes.Get_T1_LinearMotion(involvedAxis,
                new int[] { (int)(200 * xyDen / xyNum), (int)(100 * xyDen / xyNum) },
                (int)((9000 / 60) * xyDen / xyNum), 0);
            sb.AppendLine(segment.ToUserProgram());

            // G1 X200 Y200 E4 
            sb.AppendLine("// G1 X200 Y200 E4");
            involvedAxis = new List<CNCAxisId>() { CNCAxisId.A, CNCAxisId.B };
            segment = CNCSegmentTypes.Get_T1_LinearMotion(involvedAxis,
                new int[] { (int)(200 * xyDen / xyNum), (int)(200 * xyDen / xyNum) },
                (int)((9000 / 60) * xyDen / xyNum), 0);
            sb.AppendLine(segment.ToUserProgram());

            // G1 X100 Y200 E4 
            sb.AppendLine("// G1 X100 Y200 E4");
            involvedAxis = new List<CNCAxisId>() { CNCAxisId.A, CNCAxisId.B };
            segment = CNCSegmentTypes.Get_T1_LinearMotion(involvedAxis,
                new int[] { (int)(100 * xyDen / xyNum), (int)(200 * xyDen / xyNum) },
                (int)((9000 / 60) * xyDen / xyNum), 0);
            sb.AppendLine(segment.ToUserProgram());

            // G1 X100 Y100 E4 
            sb.AppendLine("// G1 X100 Y100 E4");
            involvedAxis = new List<CNCAxisId>() { CNCAxisId.A, CNCAxisId.B };
            segment = CNCSegmentTypes.Get_T1_LinearMotion(involvedAxis,
                new int[] { (int)(100 * xyDen / xyNum), (int)(100 * xyDen / xyNum) },
                (int)((9000 / 60) * xyDen / xyNum), 0);
            sb.AppendLine(segment.ToUserProgram());

            // New Eratio
            sb.AppendLine("// Update ERatio = 0");
            segment = CNCSegmentTypes.Get_T9_WriteToUserArray(
                ArrayType.GenData,
                120,
                (int)(0 * 100000));
            sb.AppendLine(segment.ToUserProgram());


            // G1 Z0.5 F180
            sb.AppendLine("// G1 Z0.5 F180");
            involvedAxis = new List<CNCAxisId>() { CNCAxisId.C };
            segment = CNCSegmentTypes.Get_T1_LinearMotion(involvedAxis,
                new int[] { (int)(0.5 * zDen / zNum) },
                (int)((180 / 60) * zDen / zNum), 0);
            sb.AppendLine(segment.ToUserProgram());

            // New Eratio
            sb.AppendLine("// Update ERatio = 0.04");
            segment = CNCSegmentTypes.Get_T9_WriteToUserArray(
                ArrayType.GenData,
                120,
                (int)(0.04 * 100000));
            sb.AppendLine(segment.ToUserProgram());


            // G1 X200 Y100 E4 F9000
            sb.AppendLine("// G1 X200 Y100 E4 F9000");
            involvedAxis = new List<CNCAxisId>() { CNCAxisId.A, CNCAxisId.B };
            segment = CNCSegmentTypes.Get_T1_LinearMotion(involvedAxis,
                new int[] { (int)(200 * xyDen / xyNum), (int)(100 * xyDen / xyNum) },
                (int)((9000 / 60) * xyDen / xyNum), 0);
            sb.AppendLine(segment.ToUserProgram());

            // G1 X200 Y200 E4 
            sb.AppendLine("// G1 X200 Y200 E4");
            involvedAxis = new List<CNCAxisId>() { CNCAxisId.A, CNCAxisId.B };
            segment = CNCSegmentTypes.Get_T1_LinearMotion(involvedAxis,
                new int[] { (int)(200 * xyDen / xyNum), (int)(200 * xyDen / xyNum) },
                (int)((9000 / 60) * xyDen / xyNum), 0);
            sb.AppendLine(segment.ToUserProgram());

            // G1 X100 Y200 E4 
            sb.AppendLine("// G1 X100 Y200 E4");
            involvedAxis = new List<CNCAxisId>() { CNCAxisId.A, CNCAxisId.B };
            segment = CNCSegmentTypes.Get_T1_LinearMotion(involvedAxis,
                new int[] { (int)(100 * xyDen / xyNum), (int)(200 * xyDen / xyNum) },
                (int)((9000 / 60) * xyDen / xyNum), 0);
            sb.AppendLine(segment.ToUserProgram());

            // G1 X100 Y100 E4 
            sb.AppendLine("// G1 X100 Y100 E4");
            involvedAxis = new List<CNCAxisId>() { CNCAxisId.A, CNCAxisId.B };
            segment = CNCSegmentTypes.Get_T1_LinearMotion(involvedAxis,
                new int[] { (int)(100 * xyDen / xyNum), (int)(100 * xyDen / xyNum) },
                (int)((9000 / 60) * xyDen / xyNum), 0);
            sb.AppendLine(segment.ToUserProgram());

            // New Eratio
            sb.AppendLine("// Update ERatio = 0");
            segment = CNCSegmentTypes.Get_T9_WriteToUserArray(
                ArrayType.GenData,
                120,
                (int)(0 * 100000));
            sb.AppendLine(segment.ToUserProgram());

            // G28 X0 Y0
            sb.AppendLine("// G28 X0 Y0");
            sb.AppendLine("// HardCode Speed = 100000 counts/s");
            sb.AppendLine("// HardCode EndSpeed = 0 counts/s");
            involvedAxis = new List<CNCAxisId>() { CNCAxisId.A, CNCAxisId.B };
            segment = CNCSegmentTypes.Get_T1_LinearMotion(involvedAxis, new int[] { 0, 0 }, 100000, 0);
            sb.AppendLine(segment.ToUserProgram());

            // M104 S100
            sb.AppendLine("// M104 S25");
            segment = CNCSegmentTypes.Get_T9_WriteToUserArray(ArrayType.GenData,
                201,
                25 * 1000);
            sb.AppendLine(segment.ToUserProgram());

            // G92 E0
            sb.AppendLine("//G92 E0");
            arrayType = ArrayType.GenData;
            startIndex = 100;
            values = new[] { 0, 0, 1, (int)ExtruderMotionModeType.SET_POSITION };
            segment = CNCSegmentTypes.Get_T18_MultipleWriteToArrayAndWait(
                arrayType,
                startIndex,
                values,
                103,
                TriggerType.EqualTo,
                (int)ExtruderMotionModeType.STANDBY);
            sb.AppendLine(segment.ToUserProgram());

            //G1 E100 F12000
            sb.AppendLine("// G1 E10 F300");
            values = new[] { 10 * 1000, (int)300 * 1000 / 60, 1, (int)ExtruderMotionModeType.PTP };
            segment = CNCSegmentTypes.Get_T18_MultipleWriteToArrayAndWait(
                ArrayType.GenData,
                100,
                values,
                103,
                TriggerType.EqualTo,
                (int)ExtruderMotionModeType.STANDBY);
            sb.AppendLine(segment.ToUserProgram());

            // G92 E0
            sb.AppendLine("//G92 E0");
            arrayType = ArrayType.GenData;
            startIndex = 100;
            values = new[] { 0, 0, 1, (int)ExtruderMotionModeType.SET_POSITION };
            segment = CNCSegmentTypes.Get_T18_MultipleWriteToArrayAndWait(
                arrayType,
                startIndex,
                values,
                103,
                TriggerType.EqualTo,
                (int)ExtruderMotionModeType.STANDBY);
            sb.AppendLine(segment.ToUserProgram());

            string fileName = @"\ConversionResults.txt";

            using (System.IO.StreamWriter file = new System.IO.StreamWriter(fileName))
            {
                file.WriteLine(sb.ToString()); // "sb" is the StringBuilder
            }

            Process.Start("notepad.exe", fileName);
        }
    }
}
