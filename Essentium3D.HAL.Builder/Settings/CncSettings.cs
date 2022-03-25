using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.HAL.Builder.Settings
{
    public class CncSettings : HseSerializableSettings<CncSettings>
    {
        public virtual double PathAcceleration { get; set; } = 10000;

        public virtual double PathDeceleration { get; set; } = 10000;

        public virtual double PathJerk { get; set; } = 6;

        public virtual double VerticalAcceleration { get; set; } = 1000;

        public virtual double VerticalDeceleration { get; set; } = 1000;

        public virtual double VerticalJerk { get; set; } = 6;

        public virtual double HomingXYSpeed { get; set; } = 100;

        public virtual bool ApplyJumpVelocity { get; set; } = true;

        public virtual int AgitoInternalFeedRateOverride { get; set; } = 100;

        public virtual double[] CopyModeXOffset { get; set; } = new double[] { 0, 400 };

        public virtual bool UseDecelSmoothing { get; set; } = true;

        public virtual int DecelSmoothingLookBack { get; set; } = 15;

        public virtual bool UseSmoothLookAhead { get; set; } = true;

        public virtual double AccelRatio_SmoothLookAhead { get; set; } = 0.5;

        public virtual double MirrorModeCenter { get; set; } = 450;

        public virtual int ToolHeadSafeDistance { get; set; } = 150;

        /// <summary>
        /// Period in ms for print buffer refill loop
        /// </summary>
        public virtual int? PrintLoopPeriod { get; set; } = 500;

        /// <summary>
        /// Number of segments that could be stored during conversion
        /// </summary>
        public virtual int ComputerBufferSize { get; set; } = 10000;

        public virtual int? StreamBufferSize { get; set; } = 50;
    }
}
