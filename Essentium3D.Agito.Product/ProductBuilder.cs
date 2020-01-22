using Essentium3D.Agito.StateMachine.Process;
using Essentium3D.Archimedes;
using Essentium3D.HAL.Builder.Factory;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Enum;

namespace Essentium3D.Agito.Product
{
    public class ProductBuilder
    {
        public PrintProcess BuildSingleHeadHSE()
        {
            SingleHeadHSE singleHeadHSE = ProductFactory.Instance.Create(ControllerType.CI_Master) as SingleHeadHSE;
            ArchimedesWrapper archimedesWrapper = new ArchimedesWrapper(singleHeadHSE);
           return new PrintProcess(archimedesWrapper);
        }

        
    }
}
