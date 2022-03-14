using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.HAL.Builder.Settings
{
    public class CalibrationSettings : HseSerializableSettings
    {
        /// <summary>
        /// Sets the minimum bed height for touch routine, triggers an error if bed position reaches this value.
        /// </summary>
        public virtual double MinZ { get; set; }

        /// <summary>
        /// Number of probes
        /// </summary>
        public virtual int FlatNumberOfPoints { get; set; }

        /// <summary>
        /// Distance between individual probes
        /// </summary>
        public virtual double FlatIncrement { get; set; }

        /// <summary>
        /// Diameter of Flat Button
        /// </summary>
        public virtual double FlatButtonDiameter { get; set; }

        /// <summary>
        /// Safe distance before starting Calibration routine
        /// </summary>
        public virtual double SafeDistance { get; set; }

        /// <summary>
        /// Default XY Speed for Calibration routine
        /// </summary>
        public virtual double RoutineXYSpeed { get; set; }

        /// <summary>
        /// Default Z Speed for Calibration routine
        /// </summary>
        public virtual double RoutineZSpeed { get; set; }
    }
}