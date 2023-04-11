using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;

using System.Collections.Generic;

namespace Essentium3D.Hse.Models
{

    /// <summary>
    /// Contains all the properties and information needed for a swap axis controller by Agito
    /// </summary>
    public class SwapAxis : Axis
    {
        #region Properties

        public Register FastHome_Reg { get; set; }

        public Register SlowHome_Reg { get; set; }

        public Register SwapSpeed_Reg { get; set; }

        public Register T0ToReference_Reg { get; set; }

        public Register T1ToReference_Reg { get; set; }

        public Register ActiveHead_Reg { get; set; }

        public Register JamRecoverSpeed_Reg { get; set; }

        public Register T0_JamRecoverDistance_Reg { get; set; }

        public Register T1_JamRecoverDistance_Reg { get; set; }

        public Register DitherRate_Reg { get; set; }

        public Register DitherAmplitude_Reg { get; set; }

        public Register DitherWait_Reg { get; set; }

        public Register SwapMaxTries_Reg { get; set; }

        public Register SlowFlagRaise_Reg { get; set; }

        public List<SwapToolhead> SwapToolHeadList { get; }

        public int FastHome
        {
            get => Messenger.GetRegister<int>(FastHome_Reg.ToString());
            set => Messenger.SetRegister(FastHome_Reg.ToString(), value);
        }

        public int SlowHome
        {
            get => Messenger.GetRegister<int>(SlowHome_Reg.ToString());
            set => Messenger.SetRegister(SlowHome_Reg.ToString(), value);
        }

        public int SwapSpeed
        {
            get => Messenger.GetRegister<int>(SwapSpeed_Reg.ToString());
            set => Messenger.SetRegister(SwapSpeed_Reg.ToString(), value);
        }

        public int T0ToReference
        {
            get => Messenger.GetRegister<int>(T0ToReference_Reg.ToString());
            set => Messenger.SetRegister(T0ToReference_Reg.ToString(), value);
        }

        public int T1ToReference
        {
            get => Messenger.GetRegister<int>(T1ToReference_Reg.ToString());
            set => Messenger.SetRegister(T1ToReference_Reg.ToString(), value);
        }

        public int ActiveHead
        {
            get => Messenger.GetRegister<int>(ActiveHead_Reg.ToString());
            set => Messenger.SetRegister(ActiveHead_Reg.ToString(), value);
        }

        public int JamRecoverSpeed
        {
            get => Messenger.GetRegister<int>(JamRecoverSpeed_Reg.ToString());
            set => Messenger.SetRegister(JamRecoverSpeed_Reg.ToString(), value);
        }

        public int T0_JamRecoverDistance
        {
            get => Messenger.GetRegister<int>(T0_JamRecoverDistance_Reg.ToString());
            set => Messenger.SetRegister(T0_JamRecoverDistance_Reg.ToString(), value);
        }

        public int T1_JamRecoverDistance
        {
            get => Messenger.GetRegister<int>(T1_JamRecoverDistance_Reg.ToString());
            set => Messenger.SetRegister(T1_JamRecoverDistance_Reg.ToString(), value);
        }

        public double DitherRate
        {
            get => Messenger.GetRegister<double>(DitherRate_Reg.ToString());
            set => Messenger.SetRegister(DitherRate_Reg.ToString(), value);
        }

        public double DitherAmplitude
        {
            get => Messenger.GetRegister<double>(DitherAmplitude_Reg.ToString());
            set => Messenger.SetRegister(DitherAmplitude_Reg.ToString(), value);
        }

        public int DitherWait
        {
            get => Messenger.GetRegister<int>(DitherWait_Reg.ToString());
            set => Messenger.SetRegister(DitherWait_Reg.ToString(), value);
        }

        public int SwapMaxTries
        {
            get => Messenger.GetRegister<int>(SwapMaxTries_Reg.ToString());
            set => Messenger.SetRegister(SwapMaxTries_Reg.ToString(), value);
        }

        public double SlowFlagRaise
        {
            get => Messenger.GetRegister<double>(SlowFlagRaise_Reg.ToString());
            set => Messenger.SetRegister(SlowFlagRaise_Reg.ToString(), value);
        }

        #endregion Properties

        #region Constructor
        public SwapAxis(PortId portId, Messenger messenger, List<SwapToolhead> swapToolHeads) : base(portId, messenger)
        {
            SwapToolHeadList = swapToolHeads;
        }
        public SwapAxis(AxisConfiguration configuration, Messenger messenger, List<SwapToolhead> swapToolHeads) : base(configuration, messenger)
        {
            SwapToolHeadList = swapToolHeads;
        }

        public SwapAxis(Messenger messenger, List<SwapToolhead> swapToolHeads) : base(messenger)
        {
            SwapToolHeadList = swapToolHeads;
        }

        #endregion Constructor
    }
}
