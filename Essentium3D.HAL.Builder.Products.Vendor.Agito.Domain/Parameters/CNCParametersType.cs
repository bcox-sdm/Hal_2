using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class CNCParametersType
    {
        public Double PathAcceleration { get; set; }

        public Double PathDeceleration { get; set; }

        public Double PathJerk { get; set; }

        public Double VerticalAcceleration { get; set; }

        public Double VerticalDeceleration { get; set; }

        public Double VerticalJerk { get; set; }

        public Double HomingXYSpeed { get; set; }

        public bool ApplyJumpVelocity { get; set; }
        public int AgitoInternalFeedRateOverride { get; set; }

        public double[] CopyModeXOffset { get; set; }
    }
}
