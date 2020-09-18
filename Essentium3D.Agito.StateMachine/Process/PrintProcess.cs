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

        public void SetActiveToolhead(int toolheadIndex)
        {
            _product.ActiveToolHead = toolheadIndex;
        }

        public void SetXPositionLimits(int toolheadIndex, int xMin, int xMax)
        {
            _product.ToolHeads[toolheadIndex].X.SetPositionLimits(xMin, xMax);
        }

        public void AutoBedLevel()
        {
            _product.ToolHeads[0].Z.SetPositionLimits(-15, 605);
            _product.ToolHeads[0].Extruder.Disable();
            _product.StartABL();
        }

        public void BedPlanarization()
        {
            //_product.BedPlanarization() //Code still needs to be encapsualed into it's own method
            throw new NotImplementedException();
        }

        public void CalculateAutoBedLevelPoints()
        {
            //Need to ask iTexico about this
            throw new NotImplementedException();
        }

        public void CalculateBedPlanarizationPoints()
        {
            //Need to ask iTexico about this
            throw new NotImplementedException();
        }

        public void CloseDoor(bool Polarity)
        {
            //Part of the IOBoard functionality
            throw new NotImplementedException();
        }

        public void EndUtilityMode()
        {
            throw new NotImplementedException();
        }

        /*
        public void GoToOpenDoor()
        {
            throw new NotImplementedException();
        }
        */

        public void Hozzle(bool Enable)
        {
            if (Enable)
            {
                _product.EnableHeater();
            }
            else
            {
                _product.DisableHeater();
            }
        }

        public void InitialExecution()
        {
            //Need to ask iTexico
            throw new NotImplementedException();
        }

        /*
        public void Jog(int Jog, bool ContinueMovement)
        {
            throw new NotImplementedException();
        }
        */

        public void LayerCorrection(bool positive)
        {
            //Jorge says we need another parameter to replace the hardcoded correctionAmount
            //Is this supposed to be active toolhead dependent
            double correctionAmount = 0.05;
            double currentZPosition = _product.ToolHeads[0].Z.Position;
            if (positive)
            {
                _product.ToolHeads[_product.ActiveToolHead].Z.SetPosition(currentZPosition + correctionAmount);
            }
            else
            {
                _product.ToolHeads[_product.ActiveToolHead].Z.SetPosition(currentZPosition - correctionAmount);
            }
        }

        /*
        //Part of the IOBoard functionality
        public void OpenDoor(bool Polarity)
        {
            throw new NotImplementedException();
        }
        */

        public void Park()
        {
            //_product.Park(); //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void Pause()
        {
            //_product.PauseCNC(); //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void RecoverBedLevel()
        {
            //_product.RecoverBedLevel(); //Still needs to be implemented
            throw new NotImplementedException();
        }

        /*
        //Unsure if necessary for this architecture
        public void Reset80v()
        {
            throw new NotImplementedException();
        }
        */

        public void ResetAxesErrors()
        {
            _product.ResetAxes();
        }

        public void ResetComponents()
        {
            throw new NotImplementedException();
        }

        public void ResetController()
        {
            throw new NotImplementedException();
        }

        public void ResetWarning()
        {
            throw new NotImplementedException();
        }

        public void Resume()
        {
            //_product.ResumeCNC(); //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void SelectFile(string fileName, string fileDirectory)  {
            _product.FileName = fileName;
            _product.FileDirectory = fileDirectory;
        }

        public void SetBedOutput(bool Output)
        {
            //Part of the IOBoard functionality
            throw new NotImplementedException();
        }

        public void SetBedTemperature(double Temperature)
        {
            //Part of the IOBoard functionality
            throw new NotImplementedException();
        }

        public void SetExtrucionCompensation(double Compensation)
        {
            //_product.SetExtrusionCompensation(Compensation); //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void SetExtrucionMultiplier(double Multiplier)
        {
            //_product.SetExtrusionMultiplier(Multiplier); //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void SetBedLevel(double z, double y, double x, bool autoBedLevel) => throw new NotImplementedException("Missing Bed Level");

        //public void SetDefaultValues(List<DefaultValue> defaultVaules) => _product.SetDefaultValues(defaultVaules);

        public void SetHozzleRefTemp(double temp) => _product.SetStandbyTemp(temp);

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

        //public void Jog(char axisId, JogType jogType, Directions directions) => _products.Jog(axisId, jogType, directions);

        public void SetXYVelocity(double velocity) => _product.XYSpeed = velocity;
        public void SetZVelocity(double velocity) => _product.ZSpeed = velocity;
        public void SetEVelocity(double velocity) => _product.ESpeed = velocity;

        public void SetXYDistance(double distance) => _product.XYDistance =distance;
        public void SetZDistance(double distance) => _product.ZDistance = distance;
        public void SetEDistance(double distance) => _product.EDistance = distance;

        public void SetOverride(double percentage)
        {
            _product.SetFeedRateOverride((int)percentage); //need to do some testing to figure out how to handle this cast properly
        }

        public void SetParkPositionE(double Position)
        {
            //_product.ToolHeads[_product.ActiveToolHead].ParkEDistance = Position; //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void SetParkPositionX(double Position)
        {
            //_product.ToolHeads[_product.ActiveToolHead].ParkXPosition = Position; //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void SetParkPositionY(double Position)
        {
            //_product.ToolHeads[_product.ActiveToolHead].ParkYPosition = Position; //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void SetParkPositionZ(double Position)
        {
            //_product.ToolHeads[_product.ActiveToolHead].ParkZDistance = Position; //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void SetPartFan(bool enable)
        {
            //_product.ToolHeads[_product.ActiveToolHead].PartFanEnable(enable); //Being worked on
            throw new NotImplementedException();
        }

        public void SetPartFanDuty(double percentage)
        {
            //_product.ToolHeads[_product.ActiveToolHead].SetPartFanDuty(percentage); //Being worked on
            throw new NotImplementedException();
        }

        /*
        //Unsure if needed for this achitecture
        public void SetSpeedMode()
        {
            throw new NotImplementedException();
        }
        */

        public void SetStandByTempetureBed(double Temp)
        {
            throw new NotImplementedException();
        }

        public void SetStandByTempetureH1(double Temp)
        {
            throw new NotImplementedException();
        }

        public void SetStandByTempetureIR1(double Temp)
        {
            throw new NotImplementedException();
        }

        public void SetStandByTempetureIR2(double Temp)
        {
            throw new NotImplementedException();
        }

        public void SetTriggerDistance(double Distance)
        {
            _product.ToolHeads[_product.ActiveToolHead].TriggerDistance = Distance;
        }

        public void SetUtilityPositionX(double Position)
        {
            //_product.ToolHeads[_product.ActiveToolHead].ParkXPosition = Position; //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void SetUtilityPositionY(double Position)
        {
            //_product.ToolHeads[_product.ActiveToolHead].ParkYPosition = Position; //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void SetUtilityPositionZ(double Position)
        {
            //_product.ToolHeads[_product.ActiveToolHead].ParkZDistance = Position; //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void SetHozzleStatus(bool value)
        {
            if (value)
                _product.ToolHeads[0].Heater.Enable();
            else
                _product.ToolHeads[0].Heater.Disable();
        }

        public void Stop(HSE_AxisID axisId)
        {
            _product.StopAxis(axisId);
        }

        public void Stop()
        {
            _product.StopAll();
        }

        public void Utility(double ParkX, double ParkY)
        {
            //Need to ask iTexico about this
            throw new NotImplementedException();
        }

        public void ZHomeCalibration()
        {
            //_product.StartHomeCalibration(); //Still needs to be implemented
            throw new NotImplementedException();
        }

        #endregion Set Values

    }
}