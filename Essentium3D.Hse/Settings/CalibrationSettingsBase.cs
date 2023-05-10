using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Support.Interfaces;

using System;

namespace Essentium3D.Hse.Settings
{
    public abstract class CalibrationSettingsBase<T> : HseSerializableSettings<T>, ICalibrationSettings where T : class, ISerializableSettings, new()
    {
        /// <summary>
        /// Sets the minimum bed height for touch routine, triggers an error if bed position reaches this value.
        /// </summary>
        public virtual double MinZ { get; set; }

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

        /// <summary>
        /// Default Z Probe Distance for Calibration Button Touch Routine
        /// </summary>
        public virtual double ProbeDistance { get; set; } = 0.5;

        /// <summary>
        /// Height of Calibration Button
        /// </summary>
        public virtual double ButtonHeight { get; set; }
    }
}