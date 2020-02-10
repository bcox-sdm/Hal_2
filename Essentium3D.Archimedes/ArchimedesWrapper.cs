using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;

namespace Essentium3D.Archimedes
{
    public class ArchimedesWrapper
    {
        public SingleHeadHSE Product { get;}
        public ArchimedesWrapper(SingleHeadHSE product)
        {
            this.Product = product;
        }

        public AxisMethods AxisMethods { get { return AxisMethods.Instance; } }
        public ControllerMethods ControllerMethods { get { return ControllerMethods.Instance; } }

        public void ResetAxes()
        {
            
        }

    }
}
