using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Models;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Settings
{
    public class ToolHeadSettings : HseSerializableSettings<ToolHeadSettings>
    {
        public virtual int Id { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual double[] Offsets { get; set; } = { 0, 0, 0, 0 };

        public virtual Dictionary<ParkOptions, double[]> ParkParameters { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual double G27_P0_1_Z { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual char TouchSensorPort { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual int TouchSensorInputNum { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual int HozzleSafetyInputNum { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual int HozzleSafetyCloseOutputNum { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual int HozzleSafetyOpenOutputNum { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual int[] OffsetRTD { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual double[] GainRTD { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual int HozzleKp { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual int HozzleKi { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual int HozzleKd { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual int HozzleFFW { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual Dictionary<WipeOptions, double[]> WipePositions { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual Dictionary<WipeOptions, double> WipeFeedrates { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual Dictionary<WipeOptions, List<double[]>> WipeMovements { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual double MappingXStart { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual double MaxExtruderErrorMMDefault { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual double MaxExtruderErrorMMPrinting { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual int Hozzle_CTE_Num { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual int Hozzle_CTE_Den { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual double TriggerDistance { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        /// <summary>
        /// Starting point per toolhead defined in X,Y,Z coordiantes
        /// </summary>
        public virtual double[] CalibrationStartPoints { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
    }
}
