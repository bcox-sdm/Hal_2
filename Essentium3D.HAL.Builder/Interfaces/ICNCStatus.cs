using Essentium3D.HAL.Builder.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.HSE_Components
{
    public interface ICNCStatus
    {
        IStatusItem IsPrinting { get; }
        IStatusItem FeedRate { get; }
        IStatusItem FeedRateOverride { get; }
        IStatusItem InMotionId { get; }
        IStatusItem LastInBufferId { get;  }
        IStatusItem Progress { get; }
        IStatusItem FIFO_Involved_Axes { get; }

        void FormatData();
    }
}
