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
        public Register JamDetectionCounter { get; set; }

        private Queue<int> SavedRegisterValues;
        public double HomePosition { get; set; }

        public double KValue {
            get
            {
                return Messenger.GetRegister<double>(CncKValue.ToString()) / (double)AuxiliaryConstants.K_VALUE_MULTIPLIER;
            }
            set
            {
                Messenger.SetRegister<double>(CncKValue.ToString(), value * AuxiliaryConstants.K_VALUE_MULTIPLIER);
            }
        }

        public HSE_AxisID ID { get; }
        public void SetRegisters()
        {
            Registers.Add(CncTarget);
            Registers.Add(CncSpeed);
            Registers.Add(CncSynchronizationEnabled);
            Registers.Add(CncMotionMode);
            Registers.Add(CncRatio);
            Registers.Add(CncKValue);
            Registers.Add(JamDetectionCounter);
            if ((Registers.Count == 0) || (Registers.FindAll(reg => reg == null).Any()))
            {
                //TODO: Create Exception for product or HAL builder
                throw new Exception("null element on extruder registers");
            }
        }

        public AgitoExtruder(AxisConfiguration configuration, Messenger messenger, HSE_AxisID extruderID) : base(configuration, messenger)
        {
            Registers = new List<Register>();
            SavedRegisterValues = new Queue<int>();
            ID = extruderID;
        }


        public void SetPosition(double position)
        {
            base.SetPosition(position, useEncoder: false);
        }

        /// <summary>
        /// Push CNC registers so that they'll be preserved during PTP modes during
        /// pauses and routines
        /// </summary>
        public void PushRegisters()
        {
            //Clear queue so we're the only print state saved
            SavedRegisterValues.Clear();

            foreach (Register r in Registers)
            {
                SavedRegisterValues.Enqueue(Messenger.GetRegister<int>(r.ToString()));
            }
        }

        /// <summary>
        /// Pop CNC registers so we continue a CNC routine after PTP mode
        /// </summary>
        public void PopRegisters(bool usePTP = true)
        {
            foreach (Register r in Registers)
            {
                Messenger.SetRegister<int>(r.ToString(), SavedRegisterValues.Dequeue());
            }
            if (usePTP)
            {
                Messenger.SetRegister<int>(CncMotionMode.ToString(), (int)ExtruderMotionModeType.PTP);
            }
            else
            {
                Messenger.SetRegister<int>(CncMotionMode.ToString(), (int)ExtruderMotionModeType.SYNC);
            }
        }

        public void ResetJamCounter() => Messenger.SetRegister<int>(JamDetectionCounter.ToString(), 0);
    }
}
