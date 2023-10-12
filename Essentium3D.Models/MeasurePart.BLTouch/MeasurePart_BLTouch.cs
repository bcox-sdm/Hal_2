using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using System;
using System.Threading;

namespace Essentium3D.DeD.Models
{
    public class MeasurePart_BLTouch : BlTouchDeviceBase
    {
        public delegate void ErrorCallbackDelegate(HseEventArgs e);

        private ErrorCallbackDelegate _errorCallback;

        IBedSettings BedSettings;

        public bool Valid { get; private set; }
        public double PartHeight { get; private set; }

        public MeasurePart_BLTouch(ErrorCallbackDelegate callback, BLTouchSettings settings, IBedSettings BedSettings) : base(settings.ComPort)
        {
            _errorCallback = callback ?? throw new Exception("Missing callback");
            this.BedSettings = BedSettings;
        }

        private void MeasurePartPrepare(IDescribe Sender, GatedEventBase ThisEvent Args)
        {
            BLTouch.StowPin();                                  // Stow pin before movement in case deployed

            Logger.WriteDebug($"Moving Z relative {safeDistance:F3}");

            CurrentToolHead.Z.MoveRelative(Directions.POSITIVE, safeDistance, routineZSpeed);
            if (MotionResult())
                throw new Exception("Error moving Z to safe distance");
            //todo can't throw an exception here
        }

        public bool MeasureHeight()
        {
            if (IsAborted)
                return false;

            if (!ZSearch(BedSettings.TouchFastSpeed) || GetAxisFault())
            {
                Logger.WriteError("Error touching part surface fast");
                return false;
            }

            if (IsAborted)
                return false;

            CurrentToolHead.Z.MoveRelative(Directions.POSITIVE, 2.0, CalibrationSettings.RoutineZSpeed);
            // Move just off the sensor
            if (IsAborted)
                return false;

            if (!ZSearch(BedSettings.TouchSlowSpeed) || GetAxisFault())
            {
                Logger.WriteError("Error touching part surface slow");
                return false;
            }

            return true;
        }

        bool IsBLTouchExtended => _currentToolhead.TouchSensor.GetState() == DigitalState.High ? false : true;

        bool IsBLTouchReady()
        {
            AlarmRelease();
            Thread.Sleep(10);
            DeployTouch();
            Thread.Sleep(100);

            return IsBLTouchExtended;
        }

        bool ZSearch(double zSearchSpeed, int toolHead = -1)
        {
            bool valid = false;
            _mre.Set();

            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string message = $"Start Touch Routine: Z axis not syncronized.";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.SYNC_AXES_ERROR, ModelNames.BlTouch, message));
                return false;
            }

            Logger.WriteDebug(" timer ");
            bool isBLTouchReady = IsBLTouchReady();

            Logger.WriteDebug("Is BLTouch ready? " + isBLTouchReady.ToString());

            if (isBLTouchReady)
            {
                AgitoToolheadBase currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];
                Logger.WriteDebug($"Starting Touch Routine");
                Z0.Enable();
                // Set parameters and start routine
                Controller101.SetRegister<int>(Registers.Controller101.Z_SEARCH_SPEED, Z0.ConvertToCounts(zSearchSpeed));
                Controller101.SetRegister<bool>(currentToolhead.Reg_StartTouchRoutine.ToString(), true);

                Thread.Sleep(10);
                int i = 0;
                while (Controller101.GetRegister<bool>(currentToolhead.Reg_StartTouchRoutine.ToString()))
                {
                    if (_mre.WaitOne(100) == false)
                        return false;
                    Thread.Sleep(100);
                    BLTouch.AlarmRelease(); // This is a shitty mask for the error of the pin not triggering. 
                    if (i++ % 10 == 0)
                        Logger.WriteDebug($"Sensor Value: {_currentToolhead.TouchSensor.GetState()}");
                }
                Logger.WriteDebug($"Sensor Value: {_currentToolhead.TouchSensor.GetState()}");
                valid = Controller101.GetRegister<bool>(Registers.Controller101.VALID_SAMPLE);
            }

            BLTouch.StowPin();
            return valid;
        }

        public virtual double GetTouchSample(int toolHead = -1)
        {
            AgitoToolheadBase currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];
            return Z0.ConvertToUserUnits(Controller101.GetRegister<int>(currentToolhead.Reg_TouchSample.ToString())) + currentToolhead.TriggerDistance;
        }

        public virtual double GetTouchSampleWithoutTriggerDist(int toolHead = -1)
        {
            AgitoToolheadBase currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];
            return Z0.ConvertToUserUnits(Controller101.GetRegister<int>(currentToolhead.Reg_TouchSample.ToString()));
        }


        protected override void HandleError()
        {
            string message = "Error in communicating with BLTouch, check sensor.";
            _errorCallback(new HseEventArgs(ErrorSeverity.Critical, (uint) HseEvents.TOUCHSENSOR_ERROR, ModelNames.BlTouch, message));
        }
    }
}
