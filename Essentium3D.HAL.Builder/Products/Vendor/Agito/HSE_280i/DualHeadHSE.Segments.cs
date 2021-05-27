namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    public partial class DualHeadHSE : SingleHeadHSE
    {
        public override void StartCNC()
        {
            EnableDynamicJogLimits = false;
            X0.SetPositionLimits(X0.MinPositionLimit, MachineParameters.FullBedMaxLimit_X0);
            X1.SetPositionLimits(MachineParameters.FullBedMinLimit_X1, X1.MaxPositionLimit);
            base.StartCNC();
            EnableDynamicJogLimits = true;
        }

        public override void RestartCNC()
        {
            X0.SetPositionLimits(X0.MinPositionLimit, MachineParameters.FullBedMaxLimit_X0);
            X1.SetPositionLimits(MachineParameters.FullBedMinLimit_X1, X1.MaxPositionLimit);
            base.RestartCNC();
        }
    }
}
