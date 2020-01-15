using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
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

        protected StateMachine<MainState, MainTrigger> _machine;
        protected MainState PreviousState;
        private static StateMachine<MainState, MainTrigger>.TriggerWithParameters<double> _temperatureTrigger;
        private readonly IRoutines _routines;
        public string UmlGraph => UmlDotGraph.Format(_machine.GetInfo()); 

        /// <summary>
        /// Constructor 
        /// </summary>
        /// <param name="routines"></param>
        public PrintProcess(IRoutines routines)
        {
            _routines = routines;
            InitializeStateMachine();
        }

        /// <summary>
        /// Execute Trigger to change state machine
        /// </summary>
        /// <param name="trigger"></param>
        private void Fire(MainTrigger trigger) => _machine.Fire(trigger);

        /// <summary>
        /// Initialize State Machine by configuring each state with its related triggers
        /// </summary>
        private void InitializeStateMachine()
        {
            CurrentState = MainState.OFF;
            _machine = new StateMachine<MainState, MainTrigger>(() => CurrentState, s => CurrentState = s);
            _temperatureTrigger = _machine.SetTriggerParameters<double>(MainTrigger.HozzleTemp);

            OffStateConfiguration.Configure(_routines,_machine);
            ConnectStateConfiguration.Configure(_routines,_machine);
            ReadyStateConfiguration.Configure(_routines,_machine);
            HomingStateConfiguration.Configure(_routines, _machine);
            JogVelStateConfiguration.Configure(_routines,_machine);
            JogDistStateConfiguration.Configure(_routines,_machine);
            ParkingStateConfiguration.Configure(_routines,_machine);
            RunningStateConfiguration.Configure(_routines,_machine);
            RecoveryStateConfiguration.Configure(_routines,_machine);
        }

        #region Properties

        /// <summary>
        /// Returns or sets current State
        /// </summary>
        public MainState CurrentState { get; set; }
        #endregion Properties


        public bool IsInState(MainState state) => _machine.IsInState(state);
        
        #region Triggers

        public void Abort() => Fire(MainTrigger.Abort);

        public void Cancel() => Fire(MainTrigger.Cancel);

        public void Connect() => Fire(MainTrigger.Connect);

        public void Halt() => Fire(MainTrigger.Halt);

        public void Homing() => Fire(MainTrigger.Home);

        public void HozzleTemp(double temp) => _machine.Fire(_temperatureTrigger, temp);

        public void JogDistance() => Fire(MainTrigger.JogDist);

        public void JogVelocity() => Fire(MainTrigger.JogVel);

        public void Pause() => Fire(MainTrigger.Pause);

        public void Resume()
        {
        }
        public void Start() => Fire(MainTrigger.Run);
        public void Stop() => Fire(MainTrigger.Stop);
        public void TurningOff() => Fire(MainTrigger.TurnOff);
        #endregion Triggers

        #region Get Values

        public dynamic GetCurrentValues() => _routines.CurrentValues();

        #endregion Get Values

        #region Set Values

        public void SelectFile(string fileName, string fileDirectory) => _routines.SetFileName(fileDirectory, fileName);

        public void SetBedLevel(double z, double y, double x, bool autoBedLevel)
        {
        }

        //public void SetDefaultValues(List<DefaultValue> defaultVaules) => _routine.SetDefaultValues(defaultVaules);
        public void SetFileDirectory(string fileDirectory)
        {
            _routines.SetFileDirectory(fileDirectory);
        }

        public void SetHozzleRefTemp(double temp)
        {
            _routines.SetHozzleRefTemp(temp);
        }

        public void SetHozzleStatus(bool value) => _routines.Hozzle(value);
        public void SetHozzleTargetTemp(double temp)
        {
            _routines.SetHozzleTargetTemp(temp);
        }

        public void SetJogEDistance(double distance)
        {
            _routines.SetJogEDistance(distance);
        }

        public void SetJogEVelocity(double velocity)
        {
            _routines.SetJogEVelocity(velocity);
        }

        public void SetJogVelocity(double velocity) => _routines.SetJogXYVelocity(velocity);
        public void SetJogXYDistance(double distance) => _routines.SetJogXYDistance(distance);
        public void SetJogZDistance(double distance) => _routines.SetJogZDistance(distance);
        public void SetJogZVelocity(double velocity) => _routines.SetJogZVelocity(velocity);
        #endregion Set Values

        #region JogDistance

        public void EJogDistance(Directions direction)
        {
            if (CurrentState == MainState.JOGGING_DIST)
                _routines.EJogDistance(direction);
        }

        public void XJogDistance(Directions direction)
        {
            if (CurrentState == MainState.JOGGING_DIST)
                _routines.XJogDistance(direction);
        }

        public void YJogDistance(Directions direction)
        {
            if (CurrentState == MainState.JOGGING_DIST)
                _routines.YJogDistance(direction);
        }

        public void ZJogDistance(Directions direction)
        {
            if (CurrentState == MainState.JOGGING_DIST)
                _routines.ZJogDistance(direction);
        }
        #endregion JogDistance

        #region JogVelocity

        public void XJogVelocity(Directions direction)
        {
            if (CurrentState == MainState.JOGGING_VEL)
                _routines.XJogVelocity(direction);
        }

        public void YJogVelocity(Directions direction)
        {
            if (CurrentState == MainState.JOGGING_VEL)
                _routines.YJogVelocity(direction);
        }
        // TODO Z
        // TODO E

        #endregion JogVelocity
    }
}