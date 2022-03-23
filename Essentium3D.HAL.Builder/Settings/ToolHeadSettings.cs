using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Models;

using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Settings
{
    public class ToolHead280T0Settings : ToolHeadSettings
    {
        public override int Id { get; set; } = 0;
        public override int TouchSensorInputNum { get; set; } = 0;
    }
    
    public class ToolHead280T1Settings : ToolHeadSettings
    {
        public override int Id { get; set; } = 1;
        public override int TouchSensorInputNum { get; set; } = 0;
    }
    
    public class ToolHead240T0Settings : ToolHeadSettings
    {
        public override int Id { get; set; } = 0;
        public override int TouchSensorInputNum { get; set; } = 9;
    }
   
    public class ToolHead240T1Settings : ToolHeadSettings
    {
        public override int Id { get; set; } = 1;
        public override int TouchSensorInputNum { get; set; } = 10;
    }

    public class ToolHeadSettings : HseSerializableSettings
    {
        public virtual int Id { get; set; }

        public virtual double[] Offsets { get; set; }

        public virtual Dictionary<ParkOptions, double[]> ParkParameters { get; set; }

        public virtual double G27_P0_1_Z { get; set; }

        public virtual char TouchSensorPort { get; set; }

        public virtual int TouchSensorInputNum { get; set; }

        public virtual int HozzleSafetyInputNum { get; set; }

        public virtual int HozzleSafetyCloseOutputNum { get; set; }

        public virtual int HozzleSafetyOpenOutputNum { get; set; }

        public virtual int[] OffsetRTD { get; set; }

        public virtual double[] GainRTD { get; set; }

        public virtual int HozzleKp { get; set; }

        public virtual int HozzleKi { get; set; }

        public virtual int HozzleKd { get; set; }

        public virtual int HozzleFFW { get; set; }

        public virtual Dictionary<WipeOptions, double[]> WipePositions { get; set; }

        public virtual Dictionary<WipeOptions, double> WipeFeedrates { get; set; }

        public virtual Dictionary<WipeOptions, List<double[]>> WipeMovements { get; set; }

        public virtual double MappingXStart { get; set; }

        public virtual double MaxExtruderErrorMMDefault { get; set; }

        public virtual double MaxExtruderErrorMMPrinting { get; set; }

        public virtual int Hozzle_CTE_Num { get; set; }

        public virtual int Hozzle_CTE_Den { get; set; }

        public virtual double TriggerDistance { get; set; }

        public virtual double[] BedXLimits { get; set; }

        public virtual double[] BedYLimits { get; set; }

        /// <summary>
        /// Starting point per toolhead defined in X,Y,Z coordiantes
        /// </summary>
        public virtual double[] CalibrationStartPoints { get; set; }
    }
}
