using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using Essentium3D.HAL.Builder.Interfaces;
namespace Essentium3D.Archimedes
{
    public class ArchimedesWrapper
    {
        public IProduct Product { get;}
        public ArchimedesWrapper(IProduct product)
        {
            Product = product;
        }

        public AxisMethods AxisMethods { get { return AxisMethods.Instance; } }
        public ControllerMethods ControllerMethods { get { return ControllerMethods.Instance; } }


    }
}
