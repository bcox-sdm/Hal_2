namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    public partial class DualHeadHSE : SingleHeadHSE
    {
        public override void StartCNC()
        {

            // Disable Dynamic Jog Limits
            EnableDynamicJogLimits = false;

            //Allow full bed to both toolheads
            SetFullBed(-1);

            // Start Print Job
            base.StartCNC();

            // Enable Dynamic Jog Limits
            EnableDynamicJogLimits = true;
        }

        public override void RestartCNC()
        {
            //Allow full bed to both toolheads
            SetFullBed(-1);

            // Restart Print Job
            base.RestartCNC();
        }
    }
}
