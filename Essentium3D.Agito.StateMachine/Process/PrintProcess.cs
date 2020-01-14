using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.HAL;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.StatesConfiguration;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using Stateless.Graph;
using System;

namespace Essentium3D.AgitoController.Process
{
    public class PrintProcess
    {
        protected MainState _currentState;
        protected StateMachine<MainState, MainTrigger> _machine;
        protected MainState _previousState;
        private static StateMachine<MainState, MainTrigger>.TriggerWithParameters<double> _temperatureTrigger;
        private bool _isBedLeveled;
        private bool _isHomed; // OnExit homing = true, OnExit connect = false
        private bool _isTouchSensorOk; // OnInternalTransition Door Open State
        private IRutines _rutines;

        // OnExit autobedlevel = true;

        public PrintProcess(IRutines rutines)
        {
            _rutines = rutines;
            InitializeStateMachine();
            _currentState.ToString();
        }

        private void Fire(MainTrigger trigger) => _machine.Fire(trigger);

        private void InitializeStateMachine()
        {
            _currentState = MainState.OFF;
            _machine = new StateMachine<MainState, MainTrigger>(() => PocessState, s => PocessState = s);
            _temperatureTrigger = _machine.SetTriggerParameters<double>(MainTrigger.HozzleTemp);

            AbortingStateConfiguration.Configure(_rutines, _machine);
            ConnectStateConfiguration.Configure(_rutines,_machine);
            HomingStateConfiguration.Configure(_rutines, _machine);
            OffStateConfiguration.Configure(_rutines, _machine);
            ReadyStateConfiguration.Configure(_rutines, _machine, _temperatureTrigger);
            RunningStateConfiguration.Configure(_rutines, _machine);
            TurningOffStateConfiguration.Configure(_rutines, _machine);
            JogVelStateConfiguration.Configure(_rutines, _machine);
            JogDistStateConfiguration.Configure(_rutines, _machine);
            HaltStateConfiguration.Configure(_rutines, _machine);
            ParkingStateConfiguration.Configure(_rutines, _machine);

            string graph = UmlDotGraph.Format(_machine.GetInfo());

            //Off();
        }

        #region Properties

        public MainState PocessState
        {
            get
            {
                return _currentState;
            }
            set
            {
                _previousState = _currentState;
                _currentState = value;
                Console.WriteLine("------------------------");
                Console.WriteLine($"Previous print state : {_previousState.ToString()}");
                Console.WriteLine($"Started print state : {_currentState.ToString()}");
            }
        }

        #endregion Properties

        #region Triggers

        public void Abort() => Fire(MainTrigger.Abort);

        public void Cancel() => Fire(MainTrigger.Cancel);

        public void Connect() => Fire(MainTrigger.Connect);

        public void Halt() => Fire(MainTrigger.Halt);

        public void Homing() => Fire(MainTrigger.Home);

        public void HozzleTemp(double temp) => _machine.Fire(_temperatureTrigger, temp);

        public void JogDistance() => Fire(MainTrigger.JogDist);

        public void JogVelocity() => Fire(MainTrigger.JogVel);

        public void Off() => Console.WriteLine($"Printer is ready to conecct... current state is {_currentState}");

        public void Pause() => Fire(MainTrigger.Pause);

        public void Resume()
        {
        }
        public void Start() => Fire(MainTrigger.Run);
        public void Stop() => Fire(MainTrigger.Stop);
        public void TurningOff() => Fire(MainTrigger.Off);
        #endregion Triggers

        #region Get Values

        public dynamic GetCurrentValues()
        {
            var results = _rutines.CurrentValues();

            switch (PocessState)
            {
                case MainState.OFF:
                    break;

                case MainState.STARTING:
                    break;

                case MainState.STARTED:
                    break;

                case MainState.ABORTING:
                    break;

                case MainState.READY:
                    break;

                case MainState.RUNNING:
                    break;

                case MainState.BED_LEVELER:
                    break;

                case MainState.STOPING:
                    break;

                case MainState.RECOVERY:
                    break;

                case MainState.CONNECT:
                    break;

                case MainState.INIT_STARED:
                    break;

                case MainState.STANDBY:
                    break;

                case MainState.JOG_VEL:
                    break;

                case MainState.HALT:
                    break;

                case MainState.HOMING:
                    break;

                case MainState.TURNING_OFF:
                    break;

                case MainState.INIT_READY:
                    break;

                case MainState.STANDBY_READY:
                    break;

                case MainState.INIT_RUNNING:
                    break;

                case MainState.RUN:
                    break;

                case MainState.DOOR_OPEN:
                    break;

                case MainState.JOG_DIST:
                    break;

                case MainState.PARKING:
                    break;

                default:
                    break;
            }

            return results;
        }

        #endregion Get Values

        #region Set Values

        public void SelectFile(string fileName, string fileDirectory) => _rutines.SetFileName(fileDirectory, fileName);

        public void SetBedLevel(double z, double y, double x, bool autoBedLevel)
        {
        }

        //public void SetDefaultValues(List<DefaultValue> defaultVaules) => _rutine.SetDefaultValues(defaultVaules);
        public void SetFileDirectory(string fileDirectory)
        {
            _rutines.SetFileDirectory(fileDirectory);
        }

        public void SetHozzleRefTemp(double temp)
        {
            _rutines.SetHozzleRefTemp(temp);
        }

        public void SetHozzleStatus(bool value) => _rutines.Hozzle(value);
        public void SetHozzleTargetTemp(double temp)
        {
            _rutines.SetHozzleTargetTemp(temp);
        }

        public void SetJogEDistance(double distance)
        {
            _rutines.SetJogEDistance(distance);
        }

        public void SetJogEVelocity(double velocity)
        {
            _rutines.SetJogEVelocity(velocity);
        }

        public void SetJogVelocity(double velocity) => _rutines.SetJogXYVelocity(velocity);

        public void SetJogXYDistance(double distance) => _rutines.SetJogXYDistance(distance);
        public void SetJogZDistance(double distance) => _rutines.SetJogZDistance(distance);

        public void SetJogZVelocity(double velocity)
        {
            _rutines.SetJogZVelocity(velocity);
        }
        #endregion Set Values

        #region JogDistance

        public void EJogDistance(Directions direction)
        {
            if (_currentState == MainState.JOG_DIST)
                _rutines.EJogDistance(direction);
        }

        public void XJogDistance(Directions direction)
        {
            if (_currentState == MainState.JOG_DIST)
                _rutines.XJogDistance(direction);
        }

        public void YJogDistance(Directions direction)
        {
            if (_currentState == MainState.JOG_DIST)
                _rutines.YJogDistance(direction);
        }

        public void ZJogDistance(Directions direction)
        {
            if (_currentState == MainState.JOG_DIST)
                _rutines.ZJogDistance(direction);
        }
        #endregion JogDistance

        #region JogVelocity

        public void XJogVelocity(Directions direction)
        {
            if (_currentState == MainState.JOG_VEL)
                _rutines.XJogVelocity(direction);
        }

        public void YJogVelocity(Directions direction)
        {
            if (_currentState == MainState.JOG_VEL)
                _rutines.YJogVelocity(direction);
        }
        // TODO Z
        // TODO E

        #endregion JogVelocity
    }
}