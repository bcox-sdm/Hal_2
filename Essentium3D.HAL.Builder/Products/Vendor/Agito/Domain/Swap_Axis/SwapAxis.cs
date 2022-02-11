using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Swap_Axis
{

    /// <summary>
    /// Contains all the properties and information needed for a swap axis controller by Agito
    /// </summary>
    public class SwapAxis : Axis
    {
        #region Properties
        public Register _fastHome_Reg { get; internal set; }
        public Register _slowHome_Reg { get; internal set; }
        public Register _swapSpeed_Reg { get; internal set; }
        public Register _T0ToReference_Reg { get; internal set; }
        public Register _T1ToReference_Reg { get; internal set; }
        public Register _ActiveHead_Reg { get; internal set; }
        public Register _JamRecoverSpeed_Reg { get; internal set; }
        public Register _T0_JamRecoverDistance_Reg { get; internal set; }
        public Register _T1_JamRecoverDistance_Reg { get; internal set; }
        public List<SwapToolHead> SwapToolHeadList { get; }

        public int FastHome
        {
            get => Messenger.GetRegister<int>(_fastHome_Reg.ToString());
            set => Messenger.SetRegister<int>(_fastHome_Reg.ToString(), value);
        }
        public int SlowHome
        {
            get => Messenger.GetRegister<int>(_slowHome_Reg.ToString());
            set => Messenger.SetRegister<int>(_slowHome_Reg.ToString(), value);
        }
        public int SwapSpeed
        {
            get => Messenger.GetRegister<int>(_swapSpeed_Reg.ToString());
            set => Messenger.SetRegister<int>(_swapSpeed_Reg.ToString(), value);
        }
        public int T0ToReference
        {
            get => Messenger.GetRegister<int>(_T0ToReference_Reg.ToString());
            set => Messenger.SetRegister<int>(_T0ToReference_Reg.ToString(), value);
        }
        public int T1ToReference
        {
            get => Messenger.GetRegister<int>(_T1ToReference_Reg.ToString());
            set => Messenger.SetRegister<int>(_T1ToReference_Reg.ToString(), value);
        }
        public int ActiveHead
        {
            get => Messenger.GetRegister<int>(_ActiveHead_Reg.ToString());
            set => Messenger.SetRegister<int>(_ActiveHead_Reg.ToString(), value);
        }
        public int JamRecoverSpeed
        {
            get => Messenger.GetRegister<int>(_JamRecoverSpeed_Reg.ToString());
            set => Messenger.SetRegister<int>(_JamRecoverSpeed_Reg.ToString(), value);
        }
        public int T0_JamRecoverDistance
        {
            get => Messenger.GetRegister<int>(_T0_JamRecoverDistance_Reg.ToString());
            set => Messenger.SetRegister<int>(_T0_JamRecoverDistance_Reg.ToString(), value);
        }
        public int T1_JamRecoverDistance
        {
            get => Messenger.GetRegister<int>(_T1_JamRecoverDistance_Reg.ToString());
            set => Messenger.SetRegister<int>(_T1_JamRecoverDistance_Reg.ToString(), value);
        }
        #endregion Properties

        #region Constructor
        public SwapAxis(PortId portId, Messenger messenger, List<SwapToolHead> swapToolHeads) : base( portId, messenger)
        {
            SwapToolHeadList = swapToolHeads;
        }
        public SwapAxis(AxisConfiguration configuration, Messenger messenger, List<SwapToolHead> swapToolHeads) : base(configuration,messenger)
        {
            SwapToolHeadList = swapToolHeads;
        }

        public SwapAxis(Messenger messenger, List<SwapToolHead> swapToolHeads) : base(messenger)
        {
            SwapToolHeadList = swapToolHeads;
        }

        #endregion Constructor
    }
}
