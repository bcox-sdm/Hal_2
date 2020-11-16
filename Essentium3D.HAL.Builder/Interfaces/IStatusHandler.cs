using Essentium3D.Framework.ModelLibrary.Printer.Client;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IStatusHandler
    {
        int RefreshCycle { get; set; }

        /// <summary>
        /// invoked in a separate Task
        /// </summary>
        Action OnCycleEnded { get; set; }

        void Start();

        void Stop();

        List<IToolHeadStatus> ToolHeadStatusList { get; }

        ICNCStatus CNCStatus { get; }
        IBedStatus BedStatus { get; }

        
    }
}

