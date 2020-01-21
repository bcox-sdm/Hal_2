using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Products.Abstract;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using Essentium3D.HAL.Builder.Factory;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Enum;
using Essentium3D.Archimedes;
using Essentium3D.Agito.StateMachine.Process;
namespace Essentium3D.Agito.Product
{
    public class ProductBuilder
    {
        public void BuildSingleHeadHSE()
        {
            SingleHeadHSE singleHeadHSE = ProductFactory.Instance.Create(ControllerType.CI_Master) as SingleHeadHSE;
            ArchimedesWrapper archimedesWrapper = new ArchimedesWrapper(singleHeadHSE);
            PrintProcess printProcess = new PrintProcess(archimedesWrapper);
        }

        
    }
}
