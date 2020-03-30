using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Messaging;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes
{
    public class Extruder : CNCAxis
    {
        public Register CncTarget {get; set; }
        public Register CncSpeed { get; set; }
        public Register CncSynchronizationEnabled { get; set; }
        public Register CncMotionMode { get; set; }
        public Register CncRatio { get; set; }
        public Register CncKValue { get; set; }
        public void SetRegisters()
        {
            Registers.Add(CncTarget);
            Registers.Add(CncSpeed);
            Registers.Add(CncSynchronizationEnabled);
            Registers.Add(CncMotionMode);
            Registers.Add(CncRatio);
            Registers.Add(CncKValue);
        }

    }
}
