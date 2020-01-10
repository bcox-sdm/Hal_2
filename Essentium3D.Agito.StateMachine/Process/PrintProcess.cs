using Essentium3D.Agito.Domain;
using Essentium3D.Agito.PrintControllers;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.StatesConfiguration;
using Essentium3D.AgitoController.Triggers;
using Essentium3D.PrinterHandler.Domain;
using Essentium3D.PrinterHandler.Domain.Enums;
using Stateless;
using Stateless.Graph;
using System;
using System.Collections.Generic;

namespace Essentium3D.AgitoController.Process
{
    public class PrintProcess
    {
        protected MainState _currentState;
        protected MainState _previousState;
        protected StateMachine<MainState, MainTrigger> _machine;
        private static StateMachine<MainState, MainTrigger>.TriggerWithParameters<double> _temperatureTrigger;
        private bool _isHomed; // OnExit homing = true, OnExit connect = false
        private bool _isTouchSensorOk; // OnInternalTransition Door Open State
        private bool _isBedLeveled; // OnExit autobedlevel = true; 

        public PrintProcess()
        {
            InitializeStateMachine();
            _currentState.ToString();
        }
        private void InitializeStateMachine()
        {
            _currentState = MainState.OFF;
            _machine = new StateMachine<MainState, MainTrigger>(() => PocessState, s => PocessState = s);
            _temperatureTrigger = _machine.SetTriggerParameters<double>(MainTrigger.HozzleTemp);


            AbortingStateConfiguration.Configure(_machine);
            ConnectStateConfiguration.Configure(_machine);
            HomingStateConfiguration.Configure(_machine);
            OffStateConfiguration.Configure(_machine);
            ReadyStateConfiguration.Configure(_machine, _temperatureTrigger);
            RunningStateConfiguration.Configure(_machine);
            TurningOffStateConfiguration.Configure(_machine);
            JogVelStateConfiguration.Configure(_machine);
            JogDistStateConfiguration.Configure(_machine);
            HaltStateConfiguration.Configure(_machine);
            ParkingStateConfiguration.Configure(_machine);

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
        #endregion

        #region Triggers
        public void Off() => Console.WriteLine($"Printer is ready to conecct... current state is {_currentState}");
        public void Resume()
        {
        }
        public void Homing() => Fire(MainTrigger.Home);
        public void Connect() => Fire(MainTrigger.Connect);
        public void Start() => Fire(MainTrigger.Run);
        public void Stop() => Fire(MainTrigger.Stop);
        public void Halt() => Fire(MainTrigger.Halt);
        public void Abort() => Fire(MainTrigger.Abort);
        public void Pause() => Fire(MainTrigger.Pause);
        public void Cancel() => Fire(MainTrigger.Cancel);
        public void TurningOff() => Fire(MainTrigger.Off);
        public void JogVelocity() => Fire(MainTrigger.JogVel);
        public void JogDistance() => Fire(MainTrigger.JogDist);
        public void HozzleTemp(double temp) => _machine.Fire(_temperatureTrigger, temp);
        #endregion

        #region Get Values
        public FullImageContract GetCurrentValues()
        {
            var results = JALOPYPrintController.Instance.CurrentValues();

            switch (PocessState)
            {
                case MainState.OFF:
                    results.Status = StateEnum.ST_OFF;
                    break;
                case MainState.STARTING:
                    results.Status = StateEnum.ST_STARTING;
                    break;
                case MainState.STARTED:
                    results.Status = StateEnum.ST_STARTED;
                    break;
                case MainState.ABORTING:
                    results.Status = StateEnum.ST_ABORTING;
                    break;
                case MainState.READY:
                    results.Status = StateEnum.ST_READY;
                    break;
                case MainState.RUNNING:
                    results.Status = StateEnum.ST_RUNNING;
                    break;
                case MainState.BED_LEVELER:
                    break;
                case MainState.STOPING:
                    results.Status = StateEnum.ST_STOPPING;
                    break;
                case MainState.RECOVERY:
                    results.Status = StateEnum.ST_RECOVERY;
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
                    results.Status = StateEnum.ST_HOMING;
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
        #endregion

        #region Set Values
        public void SetDefaultValues(List<DefaultValue> defaultVaules) => JALOPYPrintController.Instance.SetDefaultValues(defaultVaules);
        public void SetFileDirectory(string fileDirectory)
        {
            JALOPYPrintController.SetFileDirectory(fileDirectory);
        }
        public void SetHozzleStatus(bool value) => JALOPYPrintController.Hozzle(value);
        public void SelectFile(string fileName, string fileDirectory) => JALOPYPrintController.SetFileName(fileDirectory,fileName);
        public void SetBedLevel(double z, double y, double x, bool autoBedLevel)
        {

        }
        public void SetJogXYDistance(double distance) => JALOPYPrintController.SetJogXYDistance(distance);
        public void SetJogVelocity(double velocity) => JALOPYPrintController.SetJogXYVelocity(velocity);
        public void SetJogZDistance(double distance) => JALOPYPrintController.SetJogZDistance(distance);
        public void SetJogZVelocity(double velocity)
        {
            JALOPYPrintController.SetJogZVelocity(velocity);
        }
        public void SetJogEDistance(double distance)
        {
            JALOPYPrintController.SetJogEDistance(distance);
        }
        public void SetJogEVelocity(double velocity)
        {
            JALOPYPrintController.SetJogEVelocity(velocity);
        }
        public void SetHozzleTargetTemp(double temp)
        {
            JALOPYPrintController.SetHozzleTargetTemp(temp);
        }
        public void SetHozzleRefTemp(double temp)
        {
            JALOPYPrintController.SetHozzleRefTemp(temp);
        }
        #endregion

        #region JogDistance
        public void XJogDistance(Directions direction)
        {
            if (_currentState == MainState.JOG_DIST)
                JALOPYPrintController.Instance.XJogDistance(direction);
        }
        public void YJogDistance(Directions direction)
        {
            if (_currentState == MainState.JOG_DIST)
                JALOPYPrintController.Instance.YJogDistance(direction);
        }
        public void ZJogDistance(Directions direction)
        {
            if (_currentState == MainState.JOG_DIST)
                JALOPYPrintController.Instance.ZJogDistance(direction);
        }
        public void EJogDistance(Directions direction)
        {
            if (_currentState == MainState.JOG_DIST)
                JALOPYPrintController.Instance.EJogDistance(direction);
        }
        #endregion

        #region JogVelocity
        public void YJogVelocity(Directions direction)
        {
            if (_currentState == MainState.JOG_VEL)
                JALOPYPrintController.Instance.YJogVelocity(direction);
        }
        public void XJogVelocity(Directions direction)
        {
            if (_currentState == MainState.JOG_VEL)
                JALOPYPrintController.Instance.XJogVelocity(direction);
        }
        // TODO Z
        // TODO E
        #endregion

        private void Fire(MainTrigger trigger) => _machine.Fire(trigger);

    }

}
