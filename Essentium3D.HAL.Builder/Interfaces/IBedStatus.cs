using Essentium3D.HAL.Builder.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.HSE_Components
{
    public interface IBedStatus
    {
        IStatusItem IsSynchronized { get; }
        IStatusItem HomingStatZ3 { get; }
        IStatusItem HomingStatZ2 { get; }
        IStatusItem PositionZ3 { get; }
        IStatusItem PositionZ2 { get; }

    }
}
