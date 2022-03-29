using Essentium3D.HAL.Builder.Models;
using System;

namespace Essentium3D.HAL.Builder.Settings
{
    public class CalibrationSettings1 : HseSerializableSettings<CalibrationSettings1>
    {
        /// <summary>
        /// Sets the minimum bed height for touch routine, triggers an error if bed position reaches this value.
        /// </summary>
        public virtual double MinZ { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        /// <summary>
        /// Number of probes
        /// </summary>
        public virtual int FlatNumberOfPoints { get; set; } = 70;

        /// <summary>
        /// Distance between individual probes
        /// </summary>
        public virtual double FlatIncrement { get; set; } = 0.1;

        /// <summary>
        /// Diameter of Flat Button
        /// </summary>
        public virtual double FlatButtonDiameter { get; set; } = 3.0;

        /// <summary>
        /// Safe distance before starting Calibration routine
        /// </summary>
        public virtual double SafeDistance { get; set; } = 25;

        /// <summary>
        /// Default XY Speed for Calibration routine
        /// </summary>
        public virtual double RoutineXYSpeed { get; set; } = 550;

        /// <summary>
        /// Default Z Speed for Calibration routine
        /// </summary>
        public virtual double RoutineZSpeed { get; set; } = 10;
    }
}