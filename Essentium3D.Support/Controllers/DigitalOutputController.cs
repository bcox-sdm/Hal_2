using System.Linq;
using System;
using Essentium3D.Support.Settings;
using System.Diagnostics;
using Essentium3D.Support.Enumerations;
using System.Collections.Generic;
using Essentium3D.Support.Models;
using Essentium3D.Support.Extensions;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Support.Controllers
{
    public class DigitalOutputController : MonitorControllerBase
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

        public event EventHandler<ValueChangeEventArgs<bool>> OutputChanged;

        private Dictionary<int, int> _cycleCounter = new Dictionary<int, int>();
        private DigitalState _state = DigitalState.High;
        private Stopwatch _stopwatch = new Stopwatch();
        private bool _lastDigitalOutput;
        private bool _digitalOutput;
        private int _profileIndex;
        private int _index;

        #endregion Members

        #region Properties

        public bool DigitalOutput { get => _digitalOutput; set => OnDigitalOutputChanged(value); }
        public IDigitalProfileSettings Settings { get; protected set; }

        #endregion Properties

        #region Constructor

        public DigitalOutputController(IDigitalProfileSettings settings, TimeSpan interval) : this(interval)
        {
            Update(settings);
        }

        private DigitalOutputController(TimeSpan interval) : base(interval)
        {

        }

        #endregion Constructor

        #region Methods

        #region Public

        public IDigitalProfileSettings Load()
        {
            var settings = SerializableSettingsBase.Load<DigitalProfileSettings>(Settings.FileName);

            return Update(settings);
        }

        public IDigitalProfileSettings Save()
        {
            Settings.Save();

            return Settings;
        }

        public IDigitalProfileSettings Backup()
        {
            Settings.Backup();

            return Settings;
        }

        public IDigitalProfileSettings Update(IDigitalProfileSettings settings)
        {
            var state = State;

            Stop(true);

            Settings = settings ?? throw new ArgumentNullException($"Settings cannot be null");
            Settings.Save();

            ResetCycleCounter(settings);

            if (state == ControllerState.Polling)
            {
                Start(true);
            }

            return settings;
        }

        #endregion Public

        #region Protected

        protected override void StatePolling(int interval = 0)
        {
            var cycle = Settings.DigitalProfiles[_profileIndex];
            var idealElapsedMs = _index++ * LastPollingInterval;
            var highTimeMs = cycle.High.Milliseconds;
            var lowTimeMs = cycle.Low.Milliseconds;
            var periodMs = highTimeMs + lowTimeMs;
            var maxCount = cycle.MaxCount;

            if (_cycleCounter[_profileIndex] >= maxCount)
            {
                IncrementProfile();

                return;
            }
            if (periodMs <= LastPollingInterval)
            {
                IncrementProfile();

                return;
            }

            switch (_state)
            {
                case DigitalState.High:
                    {
                        DigitalOutput = true;

                        if (_stopwatch.ElapsedMilliseconds >= highTimeMs)
                        {
                            _state = DigitalState.Low;
                            _stopwatch.Restart();

                            break;
                        }

                        break;
                    }
                case DigitalState.Low:
                    {
                        DigitalOutput = false;

                        if (_stopwatch.ElapsedMilliseconds >= lowTimeMs)
                        {
                            _state = DigitalState.High;
                            _stopwatch.Restart();

                            IncrementProfile();

                            break;
                        }

                        break;
                    }
                default:
                    {
                        break;
                    }
            }

            base.StatePolling(interval);

            void IncrementProfile()
            {
                var setting = Settings.DigitalProfiles[_profileIndex];
                var count = Settings.DigitalProfiles.Count;
                var index = _profileIndex;

                if (_cycleCounter[index]++ >= setting.MaxCount)
                {
                    _cycleCounter[index] = setting.MaxCount;
                }

                _profileIndex = (++_profileIndex).Mod(count);
                _index = 0;
            }
        }

        public override void Resume(bool sync)
        {
            _stopwatch.Start();

            base.Resume(sync);
        }

        public override void Pause(bool sync)
        {
            _stopwatch.Stop();

            base.Pause(sync);
        }

        public override void Start(bool sync)
        {
            _stopwatch.Start();

            base.Start(sync);
        }

        public override void Stop(bool sync)
        {
            Reset();

            base.Stop(sync);
        }

        #endregion Protected

        #region Private

        private void OnDigitalOutputChanged(bool value)
        {
            _digitalOutput = value;

            if (_digitalOutput != _lastDigitalOutput)
            {
                OutputChanged?.Invoke(this, new ValueChangeEventArgs<bool>(_lastDigitalOutput, _digitalOutput));

                _lastDigitalOutput = _digitalOutput;
            }
        }

        private void ResetCycleCounter(IDigitalProfileSettings settings)
        {
            var count = settings.DigitalProfiles.Count;

            _cycleCounter = new Dictionary<int, int>();

            for (var i = 0; i < count; ++i)
            {
                _cycleCounter.Add(i, 0);
            }
        }

        private void Reset()
        {
            _state = DigitalState.High;
            _stopwatch.Reset();
            _profileIndex = 0;
            _index = 0;
        }
        #endregion Private

        #endregion Methods
    }
}
