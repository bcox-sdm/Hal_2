using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Swap_Axis
{

    public class SwapToolHead
    {
        #region Description
        /*
         *	Description:
         *		[None]
         *	
         *	Application:
         *		[None]
         *		
         *	Developer:
         *		[None]
         *		
         */
        #endregion Description

        #region Members

        Messenger _messenger;
        #endregion Members

        #region Properties

        public Register StartPrintMode_Reg { get; internal set; }
        public Register StartTouchMode_Reg { get; internal set; }
        public Register StartHome_Reg { get; internal set; }
        public Register PrintPosition_Reg { get; internal set; }
        public Register TouchDistance_Reg { get; internal set; }
        public Register JamRecover_Reg { get; internal set; }
        public Register Dither_Reg { get; internal set; }
        public DigitalInput TouchSensor { get; internal set; }

        public int PrintPosition
        {
            get => _messenger.GetRegister<int>(PrintPosition_Reg.ToString());
            set => _messenger.SetRegister<int>(PrintPosition_Reg.ToString(), value);
        }
        public int TouchDistance
        {
            get => _messenger.GetRegister<int>(TouchDistance_Reg.ToString());
            set => _messenger.SetRegister<int>(TouchDistance_Reg.ToString(), value);
        }

        public bool IsMoving {
            get
            {
                return _messenger.GetRegister<bool>(StartPrintMode_Reg.ToString()) 
                    || _messenger.GetRegister<bool>(StartTouchMode_Reg.ToString()) 
                    || _messenger.GetRegister<bool>(StartHome_Reg.ToString()) 
                    || _messenger.GetRegister<bool>(JamRecover_Reg.ToString());
            }
        }

        #endregion Properties

        #region Constructor

        public SwapToolHead(Messenger messenger)
        {
            _messenger = messenger;

        }

        #endregion Constructor

        #region Methods

        #region Public
        public void SetPrintMode() => _messenger.SetRegister<int>(StartPrintMode_Reg.ToString(), 1);
        public void SetTouchMode() => _messenger.SetRegister<int>(StartTouchMode_Reg.ToString(), 1);
        public void JamRecover() => _messenger.SetRegister<int>(JamRecover_Reg.ToString(), 1);
        public void Dither() => _messenger.SetRegister<int>(Dither_Reg.ToString(), 1);
        public void Home() => _messenger.SetRegister<int>(StartHome_Reg.ToString(), 1);

        #endregion Public


        #endregion Methods

    }
}
