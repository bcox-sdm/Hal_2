using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;

namespace Essentium3D.DeD.Models
{
    public class WeldCamera : IDescribe
    {
        private DoubleMethod AdjustLaserPower;

        public WeldCamera() 
        {
            AppEvents.LaserPowerControlMethod.Event += LaserPowerControlMethodHandler;
        }

        private void LaserPowerControlMethodHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleMethodArgs Args)
        {
            AdjustLaserPower = Args.ThisDoubleMethod;
        }

        #region IDescribe

        protected readonly log4net.ILog _log;
        public log4net.ILog log { get { return CommonEvents.log; } }

        public string Describe(string Preface = "") { return "AgitoTestFormHse240"; }

        #endregion
    }
}
