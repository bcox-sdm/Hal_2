using Common.Config;

namespace Essentium3D.Hse.Settings
{
    public class CncSettingsCommon : HseSerializableSettings<CncSettingsCommon>
    {

        public virtual double PathMaxVelocity { get; set; } = 1000;
        public virtual double PathAcceleration { get; set; } = 10000;

        public virtual double PathDeceleration { get; set; } = 10000;

        public virtual double PathJerk { get; set; } = 6;

        public virtual double VerticalAcceleration { get; set; } = 300;

        public virtual double VerticalDeceleration { get; set; } = 300;

        public virtual double VerticalJerk { get; set; } = 6;
        public virtual double VerticalMaxVelocity { get; set; } = 50;

        public virtual double HomingXYSpeed { get; set; } = 100;

        public virtual bool ApplyJumpVelocity { get; set; } = true;

        public virtual int AgitoInternalFeedRateOverride { get; set; } = 100;

        public virtual bool UseDecelSmoothing { get; set; } = true;

        public virtual int DecelSmoothingLookBack { get; set; } = 15;

        public virtual bool UseSmoothLookAhead { get; set; } = true;

        public virtual double AccelRatio_SmoothLookAhead { get; set; } = 0.5;

        /// <summary>
        /// Period in ms for print buffer refill loop
        /// </summary>
        public virtual int? PrintLoopPeriod { get; set; } = 100;

        /// <summary>
        /// Number of segments that could be stored during conversion
        /// </summary>
        public virtual int ComputerBufferSize { get; set; } = 10000;

        public virtual int? StreamBufferSize { get; set; } = 50;

        public double TraceEndWireRetraction { get; set; } = 3.0;   // mm

        public CncSettingsCommon Copy()
        {
            return new CncSettingsCommon
            {
                AgitoInternalFeedRateOverride = AgitoInternalFeedRateOverride,
                PathAcceleration = PathAcceleration,
                PathDeceleration = PathDeceleration,
                PathJerk = PathJerk,
                VerticalAcceleration = VerticalAcceleration,
                VerticalDeceleration = VerticalDeceleration,
                VerticalJerk = VerticalJerk,
                HomingXYSpeed = HomingXYSpeed,
                ApplyJumpVelocity = ApplyJumpVelocity,
            };
        }
    }
}
