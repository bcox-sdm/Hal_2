using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Hse.Interfaces.Peripherals;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models
{

    /// <summary>
    /// Contains all the properties and information needed for a swap axis controller by Agito
    /// </summary>
    public class SwapAxis : Axis, ISwapAxis
    {
        #region Properties

        public Register FastHome_Reg { get; set; }

        public Register SlowHome_Reg { get; set; }

        public Register SwapSpeed_Reg { get; set; }

        public Register ActiveHead_Reg { get; set; }
        public Register BackLashCompensation_Reg { get; set; }
        public Register Dither_Reg { get; set; }
        public Register JamRecoverSpeed_Reg { get; set; }

        public Register T0_JamRecoverDistance_Reg { get; set; }

        public Register T1_JamRecoverDistance_Reg { get; set; }

        public Register DitherSpeed_Reg { get; set; }

        public Register DitherAmplitude_Reg { get; set; }

        public Register DitherWait_Reg { get; set; }

        public Register SwapMaxTries_Reg { get; set; }

        public Register SlowFlagLift_Reg { get; set; }

        public List<ISwapToolhead> SwapToolHeadList { get; }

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

        public int BacklashCompensation
        {
            get => Messenger.GetRegister<int>(BackLashCompensation_Reg.ToString());
            set => Messenger.SetRegister(BackLashCompensation_Reg.ToString(), value);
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

        public double DitherRate
        {
            get => Messenger.GetRegister<double>(DitherSpeed_Reg.ToString());
            set => Messenger.SetRegister(DitherSpeed_Reg.ToString(), value);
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

        public double SlowFlagLift
        {
            get => Messenger.GetRegister<double>(SlowFlagLift_Reg.ToString());
            set => Messenger.SetRegister(SlowFlagLift_Reg.ToString(), value);
        }

        #endregion Properties

        #region Constructor
        public SwapAxis(PortId portId, Messenger messenger, List<ISwapToolhead> swapToolHeads) : base(portId, messenger)
        {
            SwapToolHeadList = swapToolHeads;
        }
        public SwapAxis(AxisConfiguration configuration, Messenger messenger, List<ISwapToolhead> swapToolHeads) : base(configuration, messenger)
        {
            SwapToolHeadList = swapToolHeads;
        }

        public SwapAxis(Messenger messenger, List<ISwapToolhead> swapToolHeads) : base(messenger)
        {
            SwapToolHeadList = swapToolHeads;
        }

        #endregion Constructor

        #region Methods
        public void StartDither() => Messenger.SetRegister(Dither_Reg.ToString(), 1);
        #endregion Methods
    }
}
