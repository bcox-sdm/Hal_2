using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IAgitoProduct : IProduct
    {
        AgitoParametersType AgitoParameters { get; }

        /// <summary>
        /// Returns string reporting the extruder registers needed to troubleshoot Essentium Function on Agito Controllers
        /// </summary>
        /// <param name="extruderId"></param>
        /// <returns></returns>
        string ReportExtruderRegisters(int extruderId = 0);
        /// <summary>
        /// Reset the programs running inside the controllers
        /// </summary>
        void ResetControllerPrograms();
    }
}
