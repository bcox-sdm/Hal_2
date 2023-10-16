using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using Essentium3D.Support.Extensions;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;

namespace Essentium3D.Hse.Models
{
    public class AgitoExtruder : Axis, IExtruder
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
        public InTargetStatType InTargetStat => (InTargetStatType)base.Messenger.GetParameter<int>("InTargetStat", base.PortIdChar);

        public double KValue
        {
            get
            {
                return Messenger.GetRegister<double>(CncKValue.ToString()) / AuxiliaryConstants.K_VALUE_MULTIPLIER;
            }
            set
            {
                Messenger.SetRegister(CncKValue.ToString(), value * AuxiliaryConstants.K_VALUE_MULTIPLIER);
            }
        }

        public AxisId ID { get; }

        public void SetRegisters()
        {
            Registers.Add(CncTarget);
            Registers.Add(CncSpeed);
            Registers.Add(CncSynchronizationEnabled);
            Registers.Add(CncMotionMode);
            Registers.Add(CncRatio);
            Registers.Add(CncKValue);
            Registers.Add(JamDetectionCounter);
            if (Registers.Count == 0 || Registers.Any(t => t == null))
            {
                //TODO: Create Exception for product or HAL builder
                throw new Exception("null element on extruder registers");
            }
        }

        /// <summary>
        /// Creates an <see cref="AgitoExtruder"/> using the <see cref="AxisConfiguration.CNCName"/> as the <seealso cref="AxisId"/>.
        /// </summary>
        public AgitoExtruder(AxisConfiguration configuration, Messenger messenger) : this(configuration, messenger, configuration.CNCName.ParseEnum<AxisId>())
        {

        }

        public AgitoExtruder(AxisConfiguration configuration, Messenger messenger, AxisId extruderID) : base(configuration, messenger)
        {
            Registers = new List<Register>();
            SavedRegisterValues = new Queue<int>();
            ID = extruderID;
        }


        public void SetPosition(double position)
        {
            SetPosition(position, useEncoder: false);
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
                if (SavedRegisterValues.Count > 0)
                {
                    Messenger.SetRegister(r.ToString(), SavedRegisterValues.Dequeue());
                }
            }
            if (usePTP)
            {
                Messenger.SetRegister(CncMotionMode.ToString(), (int)ExtruderMotionModeType.PTP);
            }
            else
            {
                Messenger.SetRegister(CncMotionMode.ToString(), (int)ExtruderMotionModeType.SYNC);
            }
        }

        public void ResetJamCounter() => Messenger.SetRegister(JamDetectionCounter.ToString(), 0);
    }
}
