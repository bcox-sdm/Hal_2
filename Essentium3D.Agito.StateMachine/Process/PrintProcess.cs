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
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.HSE_Components;

namespace Essentium3D.Agito.StateMachine.Process
{
    public partial class PrintProcess
    {
        #region Fields
        protected StateMachine<MainState, MainTrigger> Machine;
        protected MainState PreviousState;
        protected StateMachine<MainState, MainTrigger>.TriggerWithParameters<Tuple<HSE_AxisID, Directions>> JogDistTrigger;
        protected StateMachine<MainState, MainTrigger>.TriggerWithParameters<Tuple<HSE_AxisID, Directions>> JogVelTrigger;
        private readonly IProduct _product;
        public string UmlGraph => UmlDotGraph.Format(Machine.GetInfo());

        #endregion

        /// <summary>
        /// Constructor 
        /// </summary>
        /// <param name="product"></param>
        public PrintProcess(IProduct product)
        {
            _product = product;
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
            JogDistTrigger = Machine.SetTriggerParameters<Tuple<HSE_AxisID, Directions>>(MainTrigger.JogDist);
            JogVelTrigger = Machine.SetTriggerParameters<Tuple<HSE_AxisID, Directions>>(MainTrigger.JogVel);

            OffStateConfiguration.Configure(_product, Machine);
            ConnectStateConfiguration.Configure(_product, Machine);
            ReadyStateConfiguration.Configure(_product, Machine);
            HomingStateConfiguration.Configure(_product, Machine);
            JogVelStateConfiguration.Configure(_product, Machine, JogVelTrigger);
            JogDistStateConfiguration.Configure(_product, Machine, JogDistTrigger);
            ParkingStateConfiguration.Configure(_product, Machine);
            RunningStateConfiguration.Configure(_product, Machine);
            RecoveryStateConfiguration.Configure(_product, Machine);
#if DEBUG
            Machine.OnTransitioned(_OnTransitioned);
            Machine.OnUnhandledTrigger(_OnUnhandledTrigger);
#endif

#if EVENT_HANDLER
            //_product.WarningEvent += _OnWarning;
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

        public dynamic GetCurrentValues() => _product.CurrentValues();

#endregion Get Values

#region Set Values

        public void SelectFile(string fileName, string fileDirectory)  {
            _product.FileName = fileName;
            _product.FileDirectory = fileDirectory;
        }
        public void SetBedLevel(double z, double y, double x, bool autoBedLevel) => throw new NotImplementedException("Missing Bed Level");
        //public void SetDefaultValues(List<DefaultValue> defaultVaules) => _product.SetDefaultValues(defaultVaules);
        public void SetHozzleRefTemp(double temp) => _product.SetStandbyTemp(temp);
        //public void Jog(char axisId, JogType jogType, Directions directions) => _products.Jog(axisId, jogType, directions);
        public void SetXYVelocity(double velocity) => _product.XYSpeed = velocity;
        public void SetZVelocity(double velocity) => _product.ZSpeed = velocity;
        public void SetEVelocity(double velocity) => _product.ESpeed = velocity;

        public void SetXYDistance(double distance) => _product.XYDistance =distance;
        public void SetZDistance(double distance) => _product.ZDistance = distance;
        public void SetEDistance(double distance) => _product.EDistance = distance;
        public void SetHozzleStatus(bool value)
        {
            if (value)
                _product.ToolHeads[0].Heater.Enable();
            else
                _product.ToolHeads[0].Heater.Disable();
        }
        public void SetHozzleTargetTemp(double temp, HSE_HeaterID heaterID = HSE_HeaterID.H0)
        {
            if (!(CurrentState == MainState.OFF || CurrentState == MainState.CONNECTING || CurrentState == MainState.RECOVER))
            {
                switch (heaterID)
                {
                    case HSE_HeaterID.H0:
                        _product.ActiveToolHead = 0;
                        _product.SetHeaterTemp(temp);
                        break;
                    case HSE_HeaterID.H1:
                        _product.ActiveToolHead = 1;
                        _product.SetHeaterTemp(temp);
                        break;
                    default:
                        break;
                }
            }
                
        }
        public void Stop(HSE_AxisID axisId)
        {
            _product.StopAxis(axisId);
        }
#endregion Set Values

    }

}