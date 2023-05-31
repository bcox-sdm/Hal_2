using CommonApp;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Support.Models;
using System;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Use for methods that are common to multiple machines but not necessary for representing a generic FDM machine
    /// We can treat this as a "helper" class. 
    /// </summary>
    public abstract class HseCommon : HseBase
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



        #endregion Members

        #region Properties

        public override TopoState TopoEnable { get => GetTopoState(); set => SetTopoState(value); }
        public abstract HardwareCollection HardwareDevices { get; }

        public abstract ON_OFF StepMode { get; set; }
        public abstract int FeedrateOverride { get; set; }

        #endregion Properties

        #region Constructor

        public HseCommon()
        {

        }

        #endregion Constructor

        #region Methods

        #region Public
        /// <summary>
        /// Essentium Firmware version is hardcoded on three registers, this function is in charge of the Extrusion synchronization
        /// </summary>
        /// <returns></returns>
        public Version GetEssentiumFirmwareVersion()
        {
            var major = Messenger101.GetRegister<int>(RegistersCommon.MAJOR);
            var minor = Messenger101.GetRegister<int>(RegistersCommon.MINOR);
            var patch = Messenger101.GetRegister<int>(RegistersCommon.PATCH);
            return new Version(major, minor, patch);
        }

        public void CloseGCodeStream()
        {
            _gcodeSegmentStreamer?.Close();
        }

        public abstract TopoState GetTopoState();

        public abstract void SetTopoState(TopoState state);

        #endregion Public

        #region Private
        /// <summary>
        /// Returns true if error is found on routine result
        /// </summary>
        /// <param name="result"></param>
        /// <param name="location"></param>
        protected bool CheckTouchSensorError(TouchRoutineResult result, string location)
        {
            switch (result)
            {
                case TouchRoutineResult.Successful:
                    Logger.WriteInfo($"Sample: {GetTouchSample()}");
                    return false;
                default:
                    AbortCalibrationRoutine();
                    var message = $"Touch Routine T{ActiveToolHeadId} {result.ToString()}";
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint) HseEvents.TOUCHSENSOR_ERROR, location, message));
                    Z0.MinPositionLimit = Z0.InitialConfiguration.MinPositionLimit;
                    return true;
            }
        }

        #endregion Private

        #endregion Methods

        #region Nested



        #endregion Nested
    }
}
