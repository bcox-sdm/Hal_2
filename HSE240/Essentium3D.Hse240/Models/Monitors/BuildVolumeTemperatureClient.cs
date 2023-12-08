using Essentium3D.Hardware.Models;
using Essentium3D.Hse240.Data;
using Essentium3D.Support.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using static Essentium3D.Hse240.Models.Hse240;

namespace Essentium3D.Hse240.Models
{
    /// <summary>
    /// Basic temperature control of the build volume. 
    /// </summary>
    public class BuildVolumeTemperatureClient : MonitorClientBase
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
         *		This controller is created/started during the build process under createStatus() 
         *		and stopped upon disconnect() or stopRefreshData().
         *		
         */
        #endregion Description

        #region Members

        private ControlState _state = ControlState.Unknown;
        private Stopwatch _sw = new Stopwatch();
        private bool _unhandledState;
        private Hse240 _hse;

        #endregion Members

        #region Constructor

        public BuildVolumeTemperatureClient(Hse240 hse, TimeSpan period) : base(period)
        {
            _hse = hse ?? throw new Exception("Settings cannot be null");
            _state = ControlState.Off;

            Callback = StateController;
            Stop = Stopped;
        }

        #endregion Constructor

        #region Methods

        protected void Stopped()
        {
            _hse.SetAllBuildVolumeBlowerFans(int.MinValue);
            _state = ControlState.Unknown;
            _sw.Reset();
        }

        private void StateController()
        {
            try
            {
                var settings = _hse.BuildVolumeBlowerSettings;

                if (_state != ControlState.Idle)
                {
                    if (settings.DisableTemperatureMonitoring)
                    {
                        _hse.SetAllBuildVolumeBlowerFans(int.MinValue);
                        _state = ControlState.Idle;
                        _sw.Restart();
                    }
                }

                switch (_state)
                {
                    case ControlState.Idle:
                        {
                            if (!settings.DisableTemperatureMonitoring)
                            {
                                _state = ControlState.Off;
                            }

                            break;
                        }
                    case ControlState.Off:
                        {
                            var temperature = GetBuildVolumeMaxTemperature();

                            if (temperature > settings.AutoOnTemperature)
                            {
                                var speed = Math.Max(settings.AutoOnSpeed, settings.OverrideSpeed);

                                _hse.SetAllBuildVolumeBlowerFans(speed);
                                _state = ControlState.On;
                                _sw.Restart();
                            }

                            break;
                        }
                    case ControlState.On:
                        {
                            if (_sw.Elapsed.TotalMinutes > settings.AutoOnTimeMinutes)
                            {
                                _hse.SetAllBuildVolumeBlowerFans(int.MinValue);
                                _state = ControlState.Off;
                                _sw.Reset();
                            }

                            break;
                        }
                    default:
                        {
                            Console.WriteLine($"Encountered an unhandled state {_state} in {nameof(BuildVolumeTemperatureClient)}.");

                            break;
                        }
                }

                Period = _hse.BuildVolumeBlowerSettings.ControlPeriod;
            }
            catch (Exception ex) { }
        }

        #endregion Methods

        #region Nested

        private enum ControlState
        {
            Unknown,
            Idle,
            On,
            Off,
        }

        private double GetBuildVolumeMaxTemperature()
        {
            var bvHeater1 = DataManager.Instance.Peripherals.Single<OuterBedHeater>();
            var bvHeater2 = DataManager.Instance.Peripherals.Single<InfraredHeater1>();
            var bvHeater3 = DataManager.Instance.Peripherals.Single<InfraredHeater2>();
            var heaters = new List<IHeater>(3)
            {
                bvHeater1,
                bvHeater2,
                bvHeater3,
            };

            return heaters.Max(t => t.Temperature);
        }

        #endregion Nested
    }

}