using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using System.Collections.Generic;

namespace Essentium3D.Hse.Interfaces
{
    public interface IToolheadSettings
    {
        double[] CalibrationStartPoints { get; set; }
        double G27_P0_1_Z { get; set; }
        double[] GainRTD { get; set; }
        int Hozzle_CTE_Den { get; set; }
        int Hozzle_CTE_Num { get; set; }
        int HozzleFFW { get; set; }
        int HozzleKd { get; set; }
        int HozzleKi { get; set; }
        int HozzleKp { get; set; }
        int HozzleSafetyCloseOutputNum { get; set; }
        int HozzleSafetyInputNum { get; set; }
        int HozzleSafetyOpenOutputNum { get; set; }
        int Id { get; set; }
        double MappingXStart { get; set; }
        double MaxExtruderErrorMMDefault { get; set; }
        double MaxExtruderErrorMMPrinting { get; set; }
        int[] OffsetRTD { get; set; }
        double[] Offsets { get; set; }
        Dictionary<ParkOptions, double[]> ParkParameters { get; set; }
        int TouchSensorInputNum { get; set; }
        char TouchSensorPort { get; set; }
        double ToolOffset { get; set; }
        double TriggerDistance { get; set; }
        Dictionary<WipeOptions, double> WipeFeedrates { get; set; }
        Dictionary<WipeOptions, List<double[]>> WipeMovements { get; set; }
        Dictionary<WipeOptions, double[]> WipePositions { get; set; }
    }
}
