using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.HAL.Builder.Settings
{
    public class CncSettings : HseSerializableSettings
    {
        public virtual  double PathAcceleration { get; set; }

        public virtual  double PathDeceleration { get; set; }

        public virtual  double PathJerk { get; set; }

        public virtual  double VerticalAcceleration { get; set; }

        public virtual  double VerticalDeceleration { get; set; }

        public virtual  double VerticalJerk { get; set; }

        public virtual  double HomingXYSpeed { get; set; }

        public virtual  bool ApplyJumpVelocity { get; set; }

        public virtual  int AgitoInternalFeedRateOverride { get; set; }

        public virtual  double[] CopyModeXOffset { get; set; }

        public virtual  bool UseDecelSmoothing { get; set; }

        public virtual  int DecelSmoothingLookBack { get; set; }

        public virtual  bool UseSmoothLookAhead { get; set; }

        public virtual  double AccelRatio_SmoothLookAhead { get; set; }

        public virtual  double MirrorModeCenter { get; set; }

        public virtual  int ToolHeadSafeDistance { get; set; }

        /// <summary>
        /// Period in ms for print buffer refill loop
        /// </summary>
        public virtual  int? PrintLoopPeriod { get; set; }

        /// <summary>
        /// Number of segments that could be stored during conversion
        /// </summary>
        public virtual  int ComputerBufferSize { get; set; }

        public virtual  int? StreamBufferSize { get; set; }
    }
}
