using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Hardware.Enums.Teknik;
using Essentium3D.Hardware.Models;
using Essentium3D.IOBoard.IOBoardLib.Enums;
using Essentium3D.SmartFeeder.Enums;
using Essentium3D.SmartFeeder.Interfaces;
using log4net;
using System.Net;
using System.Threading;
using Microsoft.Extensions.Logging;
using NLog.Extensions.Logging;
using NLog;

namespace Essentium3D.SmartFeeder.Models
{
    public partial class ClearCoreSmartFeeder : ITorqueControl
    {
        #region Private Fields

        private double[] _previousPosition = new double[2];
        private double[] integralSteps = new double[4];
        private string _logName = "TorqueControlData.csv";
        private string _logPath = "c:\\Essentium\\LoggingData\\TorqueControl";
        private long _startTime = 0;

        #endregion Private Fields

        #region Public Properties
        public double Ki { get; set; } = 0.2;
        public double AntiWindupThreashold { get; set; } = 1.0;
        public double TorqueSetPoint { get; set; } = 8;
        public double MaxIntegral { get; set; } = 100;
        public bool EnableDataLogger { get; set; } = false;


        #endregion Public Properties

        #region Public Methods
        public void ResetIntegral(int canisterNum)
        {
            integralSteps[canisterNum] = 0;
        }

        #endregion Public Methods


        #region Private Methods
        private void ExtruderPositionHandler(IDescribe sender, GatedEventBase thisEvent, IntDoubleArgs args)
        {
            int feedrate = ConvertToPulses(FeedSpeed);
            var newPosition = args.D;
            switch (args.I)
            {
                case 0:
                    double EDiff = newPosition - _previousPosition[0];
                    FeedTorqueControl(0, EDiff);
                    FeedTorqueControl(1, EDiff);
                    _previousPosition[0] = args.D;
                    break;
                case 1:
                    EDiff = -(newPosition - _previousPosition[1]);
                    if (Math.Abs(EDiff) < 0.1)   // Ignore small movements and wait for larger differences
                        return;
                    FeedTorqueControl(2, EDiff);
                    FeedTorqueControl(3, EDiff);
                    _previousPosition[1] = args.D;
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Calculates the pulses needed to maintain filament with no tension or compression
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <param name="positionDifference"></param>
        private void FeedTorqueControl(int canisterNum, double positionDifference)
        {
            if (_canisterSM[canisterNum].State == CanisterState.AutoMode)
            {
                var feedrate = ConvertToPulses(FeedSpeed);

                // Check there is motion
                // WHY 200?? what happens if is a short motion
                MotorReadyState motorStatus = (MotorReadyState)MotorStatus[canisterNum];
                if (Math.Abs(positionDifference) > 200.0 || motorStatus.HasFlag(MotorReadyState.MOTOR_FAULTED))
                {
                    return;
                }
                else
                {
                    // Torque Compensation
                    if (TorqueAverageList[canisterNum].Count() > 0)
                        TorqueSetPoint = TorqueAverageList[canisterNum].Average() > 0 ? TorqueAverageList[canisterNum].Average() : 8;
                    double torqueError = TorqueSetPoint - Torques[canisterNum];

                    double dt = (DateTime.Now - _lastTime[canisterNum]).TotalSeconds;
                    dt = Math.Max(0.0001, dt); // Avoid division by zero
                    if (Math.Abs(torqueError) > AntiWindupThreashold && (dt < 10.0) ) // Reset integral if long time has passed
                    {
                        _integralValue[canisterNum] += Ki * torqueError * dt;
                        _integralValue[canisterNum] = Math.Max(-MaxIntegral, Math.Min(MaxIntegral, _integralValue[canisterNum]));
                    }
                    else
                        _integralValue[canisterNum] = 0;

                    _lastTime[canisterNum] = DateTime.Now;


                    double multiplier = _stepsPerMilimeter;
                    double pulses = (double)positionDifference * multiplier + _integralValue[canisterNum];
                    // WHY 1000 and why ignore more than that??
                    if (Math.Abs(pulses) < 1000)
                    {
                        // Control needs more than 2 pulses to work, accumulate small ones until exceds the minimum required
                        if (Math.Abs(pulses) <= 2.0)
                        {
                            _smallpulsesSyncMode[canisterNum] += pulses;
                            // Check if minimum and send accumulated value
                            if (_smallpulsesSyncMode[canisterNum] >= 2)
                            {
                                pulses = _smallpulsesSyncMode[canisterNum];
                                _smallpulsesSyncMode[canisterNum] = 0.0; // reset accumulator
                                MoveSteps(canisterNum, (int)pulses, feedrate);
                            }
                        }
                        else
                        {
                            MoveSteps(canisterNum, (int)pulses, feedrate);

                        }

                        if(EnableDataLogger)
                        {
                            if(!Directory.Exists(_logPath))
                            {
                                Directory.CreateDirectory(_logPath);
                            }

                            var fullName = Path.Combine(_logPath, _logName);
                            if(!File.Exists(fullName))
                            {
                                File.WriteAllText(fullName, "TimeStamp(ms),CanisterID,Pulses,PositionDifference,IntegralValue,Torque,TorqueError\n");
                            }
                            else
                            {
                                // avoid crashing the application because someone opened the file
                                try
                                {
                                    using (StreamWriter streamWriter = File.AppendText(fullName))
                                    {
                                        var timestamp = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;
                                        streamWriter.WriteLine($"{timestamp - _startTime},{canisterNum},{(int)pulses},{positionDifference:0.00},{_integralValue[canisterNum]:0.00},{Torques[canisterNum]:0.00},{torqueError:0.0}");
                                    }
                                }
                                catch (Exception)
                                {
                                }
                            }
                        }

                    }
                    else
                    {
                        Log.LogTrace("Smart Feeder Step Error: " + pulses);
                    }
                }


            }
        }

        #endregion Private Methods

    }



}
