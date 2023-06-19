using Essentium3D.Agito.Domain;
using System.Collections.Generic;
using Essentium3D.Support.Interfaces;
using System;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Enumerations;

namespace Essentium3D.Hse.Settings
{
    public abstract class ToolheadSettingsBase<T> : HseSerializableSettings<T>, IToolheadSettings where T : class, ISerializableSettings, new()
    {
        public virtual double[] Offsets { get; set; } = { 0, 0, 0, 0 };
        public abstract int Id { get; set; }
        public abstract Dictionary<ParkOptions, double[]> ParkParameters { get; set; }
        public abstract double G27_P0_1_Z { get; set; }
        public abstract char TouchSensorPort { get; set; }
        public abstract int TouchSensorInputNum { get; set; }
        public abstract int HozzleSafetyInputNum { get; set; }
        public abstract int HozzleSafetyCloseOutputNum { get; set; }
        public abstract int HozzleSafetyOpenOutputNum { get; set; }
        public abstract int[] OffsetRTD { get; set; }
        public abstract double[] GainRTD { get; set; }
        public abstract int HozzleKp { get; set; }
        public abstract int HozzleKi { get; set; }
        public abstract int HozzleKd { get; set; }
        public abstract int HozzleFFW { get; set; }
        public abstract Dictionary<WipeOptions, double[]> WipePositions { get; set; }
        public abstract Dictionary<WipeOptions, double> WipeFeedrates { get; set; }
        public abstract Dictionary<WipeOptions, List<double[]>> WipeMovements { get; set; }
        public abstract double MappingXStart { get; set; }
        public abstract double MaxExtruderErrorMMDefault { get; set; }
        public abstract double MaxExtruderErrorMMPrinting { get; set; }
        public abstract int Hozzle_CTE_Num { get; set; }
        public abstract int Hozzle_CTE_Den { get; set; }
        public abstract double ToolOffset { get; set; }
        public abstract double TriggerDistance { get; set; }
        public abstract double[] CalibrationStartPoints { get; set; }
    }
}
