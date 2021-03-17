using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.Enums;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter
{
    public sealed class ConversionState
    {
        public CNCParametersType CNCParameters { get; internal set; }
        public MachineParametersType MachineParameters { get; internal set; }
        #region Singleton
        private static ConversionState instance = null;
        private static object padlock = new object();
        ConversionState()
        {

        }

        public static ConversionState Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new ConversionState();
                    }
                }
                return instance;
            }
        }
        #endregion


        public bool IsLastMotionBlocking { get; set; } = true;
        public bool IsLastZMotion { get; set; } = false;
        public double[] LastEratio { get; set; } = new double[] {0, 0};
        public PrintMode PrintMode { get; set; } = PrintMode.SEQUENTIAL_MODE;
        public double[] CopyModeXOffset { get; set; } = new double[] { 0, 0 };

        public void InitializeParameters(CNCParametersType cncParameters, MachineParametersType machineParameters)
        {
            CNCParameters = new CNCParametersType
            {
                AgitoInternalFeedRateOverride = cncParameters.AgitoInternalFeedRateOverride,
                PathAcceleration = cncParameters.PathAcceleration,
                PathDeceleration = cncParameters.PathDeceleration,
                PathJerk = cncParameters.PathJerk,
                VerticalAcceleration = cncParameters.VerticalAcceleration,
                VerticalDeceleration = cncParameters.VerticalDeceleration,
                VerticalJerk = cncParameters.VerticalJerk,
                HomingXYSpeed = cncParameters.HomingXYSpeed,
                ApplyJumpVelocity = cncParameters.ApplyJumpVelocity,
                CopyModeXOffset = cncParameters.CopyModeXOffset
            };


            CopyModeXOffset = CNCParameters.CopyModeXOffset;
            LastEratio = new double[] { 0, 0 };
            IsLastMotionBlocking = true;
            IsLastZMotion = false;

            MachineParameters = machineParameters;

        }


    }
}
