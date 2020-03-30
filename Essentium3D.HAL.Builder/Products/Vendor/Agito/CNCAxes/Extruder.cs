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
            if ((Registers.Count == 0) || (Registers.FindAll(reg => reg == null).Any()))
            {
                //TODO: Create Exception for product or HAL builder
                throw new Exception("null element on extruder registers");
            }
        }

        public Extruder() : base()
        {
        }

        public Extruder(Messenger messenger) : base(messenger)
        {
        }


        public Extruder(AxisConfiguration configuration, Messenger messenger0) : base(configuration, messenger0)
        {
        }

        public Extruder(AxisConfiguration configuration, Messenger messenger0, Messenger messenger1) : base(configuration, messenger0, messenger1)
        {
        }
    }
}
