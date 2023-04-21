using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Models;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Hse.Interfaces.Peripherals
{
    public interface ISwapToolhead
    {


        #region Properties

        bool IsMoving { get; }
        int PrintAngle { get; set; }
        int PreloadAngle { get; set; }
        IDigitalInput TouchSensor { get; set; }
        public int JamRecoverDistance { get; set; }
        bool FlagLifted { get; set; }
        bool MonitorFlagLift { get; }
        bool StartFlagLift { set; }

        #endregion Properties


        #region Methods

        void SetPrintMode();
        void SetTouchMode();
        void JamRecover();
        void Home();
        void LiftFlag();

        #endregion Methods

    }
}
