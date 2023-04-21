using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Interfaces.Peripherals;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Hse.Models
{
    public class SwapToolhead : ISwapToolhead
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

        public Register StartPrintMode_Reg { get; set; }
        public Register StartTouchMode_Reg { get; set; }
        public Register StartHome_Reg { get; set; }
        public Register PrintAngle_Reg { get; set; }
        public Register PreloadAngle_Reg { get; set; }
        public Register JamRecover_Reg { get; set; }
        public Register StartFlagLift_Reg { get; set; }
        public Register FlagLifted_Reg { get; set; }
        public Register JamRecoverDistance_Reg { get; set; }
        public IDigitalInput TouchSensor { get; set; }

        public int PrintAngle
        {
            get => _messenger.GetRegister<int>(PrintAngle_Reg.ToString());
            set => _messenger.SetRegister(PrintAngle_Reg.ToString(), value);
        }

        public int PreloadAngle
        {
            get => _messenger.GetRegister<int>(PreloadAngle_Reg.ToString());
            set => _messenger.SetRegister(PreloadAngle_Reg.ToString(), value);
        }

        public bool IsMoving
        {
            get => _messenger.GetRegister<bool>(StartPrintMode_Reg.ToString())
                    || _messenger.GetRegister<bool>(StartTouchMode_Reg.ToString())
                    || _messenger.GetRegister<bool>(StartHome_Reg.ToString())
                    || _messenger.GetRegister<bool>(JamRecover_Reg.ToString());
        }

        public int JamRecoverDistance
        {
            get => _messenger.GetRegister<int>(JamRecoverDistance_Reg.ToString());
            set => _messenger.SetRegister(JamRecoverDistance_Reg.ToString(), value);
        }

        public bool StartFlagLift { set => _messenger.SetRegister(StartFlagLift_Reg.ToString(), value); }
        
        public bool MonitorFlagLift => _messenger.GetRegister<bool>(StartFlagLift_Reg.ToString());
        
        public bool FlagLifted
        {
            get => _messenger.GetRegister<bool>(FlagLifted_Reg.ToString());
            set => _messenger.SetRegister(FlagLifted_Reg.ToString(), value);
        }

        #endregion Properties

        #region Constructor

        public SwapToolhead(Messenger messenger)
        {
            _messenger = messenger;

        }

        #endregion Constructor

        #region Methods

        #region Public

        public void SetPrintMode() => _messenger.SetRegister(StartPrintMode_Reg.ToString(), 1);
        public void SetTouchMode() => _messenger.SetRegister(StartTouchMode_Reg.ToString(), 1);
        public void JamRecover() => _messenger.SetRegister(JamRecover_Reg.ToString(), 1);
        public void Home() => _messenger.SetRegister(StartHome_Reg.ToString(), 1);
        public void LiftFlag() => _messenger.SetRegister(StartFlagLift_Reg.ToString(), 1);

        #endregion Public


        #endregion Methods

    }
}
