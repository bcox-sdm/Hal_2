using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Products.Agito.Vendor.Domain.Swap_Axis;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Swap_Axis;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface ISwapAxis
    {
        SwapParametersType SwapParameters { get;}
        ISwapAxisStatus SwapAxisStatus { get; set; }

        void SetSwapAxisParameters();
        void SetToolhead(HSE_ToolHeadID toolHeadID, ToolHeadMode mode);

        void StartDither(HSE_ToolHeadID toolHeadID);
        void StopDither();

    }
}
