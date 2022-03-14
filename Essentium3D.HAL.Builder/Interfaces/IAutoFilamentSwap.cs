using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters.Features;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IAutoFilamentSwap
    {
        AutofilamentFeederParametersType AutofilamentFeederParameters { get; }
        FilamentSwapParametersType FilamentSwapParameters { get; }

        bool CanisterLoad(Feeder canisterNum, string canisterMaterial);
        bool CanisterUnload(Feeder canisterNum, string canisterMaterial);
        bool FillamentSwap(Feeder activeCanBeforeSwap);
        void SendMessagetoClearCore(string msg);
    }
}
