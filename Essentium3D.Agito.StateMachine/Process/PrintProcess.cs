#define EVENT_HANDLER

using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.StatesConfiguration;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using Stateless.Graph;
using System;
using System.Collections.Generic;
using Essentium3D.Agito.ErrorHandler;
using Essentium3D.Agito.Domain.Utilities;

namespace Essentium3D.Agito.StateMachine.Process
{
    public partial class PrintProcess
    {
        #region Fields
        protected StateMachine<MainState, MainTrigger> Machine;
        protected MainState PreviousState;
        protected StateMachine<MainState, MainTrigger>.TriggerWithParameters<Tuple<string, Directions>> JogDistTrigger;
        protected StateMachine<MainState, MainTrigger>.TriggerWithParameters<Tuple<string, Directions>> JogVelTrigger;
        private readonly IRoutines _routines;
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
            JogDistTrigger = Machine.SetTriggerParameters<Tuple<string, Directions>>(MainTrigger.JogDist);
            JogVelTrigger = Machine.SetTriggerParameters<Tuple<string, Directions>>(MainTrigger.JogVel);

            OffStateConfiguration.Configure(_routines, Machine);
            ConnectStateConfiguration.Configure(_routines, Machine);
            ReadyStateConfiguration.Configure(_routines, Machine);
            HomingStateConfiguration.Configure(_routines, Machine);
            JogVelStateConfiguration.Configure(_routines, Machine, JogVelTrigger);
            JogDistStateConfiguration.Configure(_routines, Machine, JogDistTrigger);
            ParkingStateConfiguration.Configure(_routines, Machine);
            RunningStateConfiguration.Configure(_routines, Machine);
            RecoveryStateConfiguration.Configure(_routines, Machine);
#if DEBUG
            Machine.OnTransitioned(_OnTransitioned);
            Machine.OnUnhandledTrigger(_OnUnhandledTrigger);
#endif

#if EVENT_HANDLER
            _routines.WarningEvent += _OnWarning;
#endif
        }

#if DEBUG
        private static void _OnTransitioned(StateMachine<MainState, MainTrigger>.Transition obj)
        {
            Logger.WriteLine($"State Transition| Source:{obj.Source}| Trigger:{obj.Trigger} | Destination:{obj.Destination}");
        }
        
        private static void _OnUnhandledTrigger(MainState state, MainTrigger trigger)
        {
            Logger.WriteLine($"Invalid Trigger:{Enum.GetName(typeof(MainTrigger), trigger)} | Source:{Enum.GetName(typeof(MainState), state)}");
        }

#endif

#if EVENT_HANDLER
        private  void _OnWarning(object sender, AgitoWrapperEventArgs e)
        {
            Logger.WriteLine($"Error in Module: {e.Module} with Code: {e.Code}");
            Machine.Fire(MainTrigger.NonCriticalError);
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



#region Get Values

        public dynamic GetCurrentValues() => _routines.CurrentValues();

#endregion Get Values

#region Set Values

        public void SelectFile(string fileName, string fileDirectory)  {
            _routines.FileName = fileName;
            _routines.FileDirectory = fileDirectory;
        }
        public void SetBedLevel(double z, double y, double x, bool autoBedLevel) => throw new NotImplementedException("Missing Bed Level");
        //public void SetDefaultValues(List<DefaultValue> defaultVaules) => _routine.SetDefaultValues(defaultVaules);
        public void SetHozzleRefTemp(double temp) => _routines.SetHozzleRefTemp(temp);
        //public void Jog(char axisId, JogType jogType, Directions directions) => _routines.Jog(axisId, jogType, directions);
        public void SetXYVelocity(double velocity) => _routines.SetXYVelocity(velocity);
        public void SetZVelocity(double velocity) => _routines.SetZVelocity(velocity);
        public void SetEVelocity(double velocity) => _routines.SetEVelocity(velocity);

        public void SetXYDistance(double distance) => _routines.SetXYDistance(distance);
        public void SetZDistance(double distance) => _routines.SetZDistance(distance);
        public void SetEDistance(double distance) => _routines.SetEDistance(distance);
        public void SetHozzleStatus(bool value) => _routines.Hozzle(value);
        public void SetHozzleTargetTemp(double temp)
        {
            if (!(CurrentState == MainState.OFF || CurrentState == MainState.CONNECTING || CurrentState == MainState.RECOVER))
                _routines.SetHozzleTargetTemp(temp);
        }
        public void Stop(string axisId)
        {
            _routines.Stop(axisId);
        }
#endregion Set Values

    }

}