using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.StatesConfiguration;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using Stateless.Graph;
using System;
using System.CodeDom;
using System.Collections.Generic;
using Essentium3D.Archimedes;
namespace Essentium3D.Agito.StateMachine.Process
{
    public class PrintProcess
    {
        #region Fields
        protected StateMachine<MainState, MainTrigger> Machine;
        protected MainState PreviousState;
        protected StateMachine<MainState, MainTrigger>.TriggerWithParameters<Tuple<char, Directions>> JogDistTrigger;
        protected StateMachine<MainState, MainTrigger>.TriggerWithParameters<Tuple<char, Directions>> JogVelTrigger;
        private readonly IRoutines _routines;
        private readonly ArchimedesWrapper archimedes;
        public string UmlGraph => UmlDotGraph.Format(Machine.GetInfo());

        #endregion

        /// <summary>
        /// Constructor 
        /// </summary>
        /// <param name="routines"></param>
        public PrintProcess(IRoutines routines)
        {
            _routines = routines;
            InitializeStateMachine();
        }

        public PrintProcess(ArchimedesWrapper archimedes)
        {
            this.archimedes = archimedes;
            InitializeStateMachine();
        }

        /// <summary>
        /// Execute Trigger to change state machine
        /// </summary>
        /// <param name="trigger"></param>
        private void Fire(MainTrigger trigger) => Machine.Fire(trigger);

        /// <summary>
        /// Initialize State Machine by configuring each state with its related triggers
        /// </summary>
        private void InitializeStateMachine()
        {
            CurrentState = MainState.OFF;
            Machine = new StateMachine<MainState, MainTrigger>(() => CurrentState, s => CurrentState = s);
            JogDistTrigger = Machine.SetTriggerParameters<Tuple<char, Directions>>(MainTrigger.JogDist);
            JogVelTrigger = Machine.SetTriggerParameters<Tuple<char, Directions>>(MainTrigger.JogVel);

            OffStateConfiguration.Configure(_routines,Machine);
            ConnectStateConfiguration.Configure(_routines,Machine);
            ReadyStateConfiguration.Configure(_routines,Machine);
            HomingStateConfiguration.Configure(_routines, Machine);
            JogVelStateConfiguration.Configure(_routines,Machine, JogVelTrigger);
            JogDistStateConfiguration.Configure(_routines,Machine, JogDistTrigger);
            ParkingStateConfiguration.Configure(_routines,Machine);
            RunningStateConfiguration.Configure(_routines,Machine);
            RecoveryStateConfiguration.Configure(_routines,Machine);
#if DEBUG
            Machine.OnTransitioned(_OnTransitioned);
#endif


        }

#if DEBUG
        private static void _OnTransitioned(StateMachine<MainState, MainTrigger>.Transition obj)
        {
            Console.WriteLine($"State Transition| Source:{obj.Source}| Trigger:{obj.Trigger} | Destination:{obj.Destination}");
        }
#endif

        #region Properties

        public MainState CurrentState { get; set; }
        public IEnumerable<MainTrigger> PermittedTriggers => Machine.PermittedTriggers;
        public bool EnableDebug { get; set; }

        #endregion Properties

        #region State Machine Methods

        public bool IsInState(MainState state) => Machine.IsInState(state);
        public bool CanFire(MainTrigger trigger) => Machine.CanFire(trigger);

        #endregion

        #region Triggers

        public void NonCriticalError() => Fire(MainTrigger.NonCriticalError);
        public void CriticalError() => Fire(MainTrigger.CriticalError);
        public void Abort() => Fire(MainTrigger.Abort);
        public void Cancel() => Fire(MainTrigger.Cancel);
        public void Connect() => Fire(MainTrigger.Connect);
        public void Halt() => Fire(MainTrigger.Halt);
        public void Homing() => Fire(MainTrigger.Home);
        public void Pause() => Fire(MainTrigger.Pause);
        public void Resume() => Fire(MainTrigger.Resume);
        public void Start() => Fire(MainTrigger.Run);
        public void Stop() => Fire(MainTrigger.Stop);
        public void TurningOff() => Fire(MainTrigger.TurnOff);
        public void EJogDistance(Directions direction) =>
            Machine.Fire(JogDistTrigger, new Tuple<char, Directions>('E', direction));
        public void XJogDistance(Directions direction) =>
            Machine.Fire(JogDistTrigger, new Tuple<char, Directions>('X', direction));
        public void YJogDistance(Directions direction) =>
            Machine.Fire(JogDistTrigger, new Tuple<char, Directions>('Y', direction));
        public void ZJogDistance(Directions direction) =>
            Machine.Fire(JogDistTrigger, new Tuple<char, Directions>('Z', direction));
        public void XJogVelocity(Directions direction) =>
            Machine.Fire(JogVelTrigger, new Tuple<char, Directions>('X', direction));
        public void YJogVelocity(Directions direction) =>
            Machine.Fire(JogVelTrigger, new Tuple<char, Directions>('Y', direction));
        public void ZJogVelocity(Directions direction) =>
            Machine.Fire(JogVelTrigger, new Tuple<char, Directions>('Z', direction));
        public void EJogVelocity(Directions direction) =>
            Machine.Fire(JogVelTrigger, new Tuple<char, Directions>('E', direction));

        #endregion Triggers

        #region Get Values

        public dynamic GetCurrentValues() => _routines.CurrentValues();

        #endregion Get Values

        #region Set Values

        public void SelectFile(string fileName, string fileDirectory) => _routines.SetFileName(fileDirectory, fileName);
        public void SetBedLevel(double z, double y, double x, bool autoBedLevel) => throw new NotImplementedException("Missing Bed Level");
        //public void SetDefaultValues(List<DefaultValue> defaultVaules) => _routine.SetDefaultValues(defaultVaules);
        public void SetFileDirectory(string fileDirectory) =>_routines.SetFileDirectory(fileDirectory);
        public void SetHozzleRefTemp(double temp) =>_routines.SetHozzleRefTemp(temp);
        public void SetJogEDistance(double distance) => _routines.SetJogEDistance(distance);
        public void SetJogEVelocity(double velocity) =>_routines.SetJogEVelocity(velocity);
        public void SetJogVelocity(double velocity) => _routines.SetJogXYVelocity(velocity);
        public void SetJogXYDistance(double distance) => _routines.SetJogXYDistance(distance);
        public void SetJogZDistance(double distance) => _routines.SetJogZDistance(distance);
        public void SetJogZVelocity(double velocity) => _routines.SetJogZVelocity(velocity);
        public void SetHozzleStatus(bool value) => _routines.Hozzle(value);
        public void SetHozzleTargetTemp(double temp)
        {
            if (!(CurrentState == MainState.OFF || CurrentState == MainState.CONNECTING || CurrentState == MainState.RECOVER))
                _routines.SetHozzleTargetTemp(temp);
        }

        #endregion Set Values

    }

}