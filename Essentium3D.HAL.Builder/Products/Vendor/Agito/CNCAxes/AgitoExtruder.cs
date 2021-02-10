using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Interfaces;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.Agito.Core;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes
{
    public class AgitoExtruder : Axis, IExtruderHSE, IExtruderConvertable
    {

        public List<Register> Registers { get; set; }
        public Register CncTarget { get; set; }
        public Register CncSpeed { get; set; }
        public Register CncSynchronizationEnabled { get; set; }
        public Register CncMotionMode { get; set; }
        public Register CncRatio { get; set; }
        public Register CncKValue { get; set; }

        public HSE_AxisID ID { get; }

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

        public AgitoExtruder(AxisConfiguration configuration, Messenger messenger, HSE_AxisID extruderID) : base(configuration, messenger)
        {
            Registers = new List<Register>();
            ID = extruderID;
        }


        public void SetPosition(double position)
        {
            base.SetPosition(position, useEncoder: false);
        }
    }
}
