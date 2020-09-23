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
using Essentium3D.Agito.StateMachine.Interfaces;
using Essentium3D.Agito.StateMachine.Enums;
using System.Runtime.Remoting.Channels;

namespace Essentium3D.Agito.StateMachine.Process
{    public partial class PrintProcess : IPrinterMethods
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

        /// <summary>
        /// 
        /// </summary>
        public void SetActiveToolhead(int toolheadIndex)
        {
            _product.ActiveToolHead = toolheadIndex;
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetXPositionLimits(int toolheadIndex, int xMin, int xMax)
        {
            _product.ToolHeads[toolheadIndex].X.SetPositionLimits(xMin, xMax);
        }

        /// <summary>
        /// 
        /// </summary>
        public void AutoBedLevel()
        {
            if (CurrentState == MainState.READY)
            {
                _product.ToolHeads[0].Z.SetPositionLimits(-15, 605);
                _product.ToolHeads[0].Extruder.Disable();
                _product.StartABL();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public void BedPlanarization()
        {
            //_product.BedPlanarization() //Code still needs to be encapsualed into it's own method
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void CalculateAutoBedLevelPoints()
        {
            //Need to ask iTexico about this
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void CalculateBedPlanarizationPoints()
        {
            //Need to ask iTexico about this
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void CloseDoor(bool Polarity)
        {
            //Part of the IOBoard functionality
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void EndUtilityMode()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void GoToOpenDoor()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Enable or disable the heater of the current active toolhead
        /// </summary>
        /// <param name="Enable"></param>
        public void Hozzle(bool Enable)
        {
            if (!(CurrentState == MainState.OFF || CurrentState == MainState.CONNECTING || CurrentState == MainState.RUNNING || CurrentState == MainState.RECOVER))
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
        }

        /// <summary>
        /// 
        /// </summary>
        public void InitialExecution()
        {
            //Need to ask iTexico
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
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

        //Part of the IOBoard functionality
        /// <summary>
        /// 
        /// </summary>
        public void OpenDoor(bool Polarity)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void Pause()
        {
            //_product.PauseCNC(); //Still needs to be implemented
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void RecoverBedLevel()
        {
            //_product.RecoverBedLevel(); //Still needs to be implemented
            throw new NotImplementedException();
        }

        //Unsure if necessary for this architecture
        /// <summary>
        /// 
        /// </summary>
        public void Reset80v()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void ResetAxesErrors()
        {
            _product.ResetAxes();
        }

        /// <summary>
        /// 
        /// </summary>
        public void ResetComponents()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void ResetController()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void ResetWarning()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void Resume()
        {
            //_product.ResumeCNC(); //Still needs to be implemented
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SelectFile(string fileName, string fileDirectory)  {
            if (CurrentState == MainState.READY) 
            {
                _product.FileName = fileName;
                _product.FileDirectory = fileDirectory;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetBedOutput(bool Output)
        {
            //Part of the IOBoard functionality
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetBedTemperature(double Temperature)
        {
            //Part of the IOBoard functionality
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetExtrucionCompensation(double Compensation)
        {
            //_product.SetExtrusionCompensation(Compensation); //Still needs to be implemented
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetExtrucionMultiplier(double Multiplier)
        {
            //_product.SetExtrusionMultiplier(Multiplier); //Still needs to be implemented
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetBedLevel(double z, double y, double x, bool autoBedLevel)
        {
            throw new NotImplementedException();
        }

        //public void SetDefaultValues(List<DefaultValue> defaultVaules) => _product.SetDefaultValues(defaultVaules);

        /// <summary>
        /// 
        /// </summary>
        public void SetHozzleRefTemp(double temp) => _product.SetStandbyTemp(temp);

        /// <summary>
        /// 
        /// </summary>
        public void SetHozzleTargetTemp(double temp)
        {
            if (!(CurrentState == MainState.OFF || CurrentState == MainState.CONNECTING || CurrentState == MainState.RECOVER))
            {
                _product.SetHeaterTemp(temp);
            }

        }

        /// <summary>
        /// 
        /// </summary>
        public void Jog(int jog, bool ContinueMovement)
        {
            /*
             * If we could get the parameters we need for Agito from Thales then this
             * method would be unnecessary as we could directly invoke the Jog Trigger
            */

            HSE_AxisID axisId;

            switch ((JogDirection)jog)
            {
                case JogDirection.XPlus:
                    axisId = _product.ActiveToolHead == 0 ? HSE_AxisID.X0 : HSE_AxisID.X1;
                    Jog(axisId, JogType.DISTANCE, Directions.POSITIVE);
                    break;
                case JogDirection.XLess:
                    axisId = _product.ActiveToolHead == 0 ? HSE_AxisID.X0 : HSE_AxisID.X1;
                    Jog(axisId, JogType.DISTANCE, Directions.NEGATIVE);
                    break;
                case JogDirection.YPlus:
                    axisId = _product.ActiveToolHead == 0 ? HSE_AxisID.Y0 : HSE_AxisID.Y1;
                    Jog(axisId, JogType.DISTANCE, Directions.POSITIVE);
                    break;
                case JogDirection.YLess:
                    axisId = _product.ActiveToolHead == 0 ? HSE_AxisID.Y0 : HSE_AxisID.Y1;
                    Jog(axisId, JogType.DISTANCE, Directions.NEGATIVE);
                    break;
                case JogDirection.StayXPlus:
                    axisId = _product.ActiveToolHead == 0 ? HSE_AxisID.X0 : HSE_AxisID.X1;
                    if (ContinueMovement)
                    {
                        Jog(axisId, JogType.VELOCITY, Directions.POSITIVE);
                    }
                    else
                    {
                        _product.StopAxis(axisId);
                    }
                    break;
                case JogDirection.StayXLess:
                    axisId = _product.ActiveToolHead == 0 ? HSE_AxisID.X0 : HSE_AxisID.X1;
                    if (ContinueMovement) 
                    {
                        Jog(axisId, JogType.VELOCITY, Directions.NEGATIVE);
                    }
                    else
                    {
                        _product.StopAxis(axisId);
                    }
                    break;
                case JogDirection.StayYPlus:
                    axisId = _product.ActiveToolHead == 0 ? HSE_AxisID.Y0 : HSE_AxisID.Y1;
                    if (ContinueMovement)
                    {
                        Jog(axisId, JogType.VELOCITY, Directions.POSITIVE);

                    }
                    else
                    {
                        _product.StopAxis(axisId);
                    }
                    break;
                case JogDirection.StayYLess:
                    axisId = _product.ActiveToolHead == 0 ? HSE_AxisID.Y0 : HSE_AxisID.Y1;
                    if (ContinueMovement)
                    {
                        Jog(axisId, JogType.VELOCITY, Directions.NEGATIVE);

                    }
                    else
                    {
                        _product.StopAxis(axisId);
                    }
                    break;
                case JogDirection.BedUp:
                    Jog(HSE_AxisID.Z1, JogType.DISTANCE, Directions.POSITIVE);
                    break;
                case JogDirection.BedDown:
                    Jog(HSE_AxisID.Z1, JogType.DISTANCE, Directions.NEGATIVE);
                    break;
                case JogDirection.StayBedUp:
                    if (ContinueMovement)
                    {
                        Jog(HSE_AxisID.Z1, JogType.VELOCITY, Directions.POSITIVE);
                    }
                    else
                    {
                        _product.StopAxis(HSE_AxisID.Z1);
                    }
                    break;
                case JogDirection.StayBedDown:
                    if (ContinueMovement)
                    {
                        Jog(HSE_AxisID.Z1, JogType.VELOCITY, Directions.NEGATIVE);
                    }
                    else
                    {
                        _product.StopAxis(HSE_AxisID.Z1);
                    }
                    break;
                case JogDirection.RetractE:
                    axisId = _product.ActiveToolHead == 0 ? HSE_AxisID.E0 : HSE_AxisID.E1;
                    Jog(axisId, JogType.DISTANCE, Directions.NEGATIVE);
                    break;
                case JogDirection.Extrude:
                    axisId = _product.ActiveToolHead == 0 ? HSE_AxisID.E0 : HSE_AxisID.E1;
                    Jog(axisId, JogType.DISTANCE, Directions.POSITIVE);
                    break;
                case JogDirection.StayRetractE:
                    axisId = _product.ActiveToolHead == 0 ? HSE_AxisID.E0 : HSE_AxisID.E1;
                    if (ContinueMovement)
                    {
                        Jog(axisId, JogType.VELOCITY, Directions.NEGATIVE);
                    }
                    else
                    {
                        _product.StopAxis(axisId);
                    }
                    break;
                case JogDirection.StayExtrude:
                    axisId = _product.ActiveToolHead == 0 ? HSE_AxisID.E0 : HSE_AxisID.E1;
                    if (ContinueMovement)
                    {
                        Jog(axisId, JogType.VELOCITY, Directions.POSITIVE);
                    }
                    else
                    {
                        _product.StopAxis(axisId);
                    }
                    break;
            }

            throw new NotImplementedException();
        }
        //public void Jog(char axisId, JogType jogType, Directions directions) => _products.Jog(axisId, jogType, directions);

        /// <summary>
        /// 
        /// </summary>
        public void SetXYVelocity(double velocity) => _product.XYSpeed = velocity;

        /// <summary>
        /// 
        /// </summary>
        public void SetZVelocity(double velocity) => _product.ZSpeed = velocity;

        /// <summary>
        /// 
        /// </summary>
        public void SetEVelocity(double velocity) => _product.ESpeed = velocity;

        /// <summary>
        /// 
        /// </summary>
        public void SetXYDistance(double distance) => _product.XYDistance =distance;

        /// <summary>
        /// 
        /// </summary>
        public void SetZDistance(double distance) => _product.ZDistance = distance;

        /// <summary>
        /// 
        /// </summary>
        public void SetEDistance(double distance) => _product.EDistance = distance;

        /// <summary>
        /// 
        /// </summary>
        public void SetOverride(double percentage)
        {
            _product.SetFeedRateOverride((int)percentage); //need to do some testing to figure out how to handle this cast properly
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetParkPositionE(double Position)
        {
            //_product.ToolHeads[_product.ActiveToolHead].ParkEDistance = Position; //Still needs to be implemented
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetParkPositionX(double Position)
        {
            //_product.ToolHeads[_product.ActiveToolHead].ParkXPosition = Position; //Still needs to be implemented
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetParkPositionY(double Position)
        {
            //_product.ToolHeads[_product.ActiveToolHead].ParkYPosition = Position; //Still needs to be implemented
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetParkPositionZ(double Position)
        {
            //_product.ToolHeads[_product.ActiveToolHead].ParkZDistance = Position; //Still needs to be implemented
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetPartFan(bool enable)
        {
            //_product.ToolHeads[_product.ActiveToolHead].PartFanEnable(enable); //Being worked on
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetPartFanDuty(double percentage)
        {
            //_product.ToolHeads[_product.ActiveToolHead].SetPartFanDuty(percentage); //Being worked on
            throw new NotImplementedException();
        }

        //Unsure if needed for this achitecture
        /// <summary>
        /// 
        /// </summary>
        public void SetSpeedMode()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetStandByTempetureBed(double Temp)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetStandByTempetureH1(double Temp)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetStandByTempetureIR1(double Temp)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetStandByTempetureIR2(double Temp)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetTriggerDistance(double Distance)
        {
            _product.ToolHeads[_product.ActiveToolHead].TriggerDistance = Distance;
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetUtilityPositionX(double Position)
        {
            //_product.ToolHeads[_product.ActiveToolHead].ParkXPosition = Position; //Still needs to be implemented
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetUtilityPositionY(double Position)
        {
            //_product.ToolHeads[_product.ActiveToolHead].ParkYPosition = Position; //Still needs to be implemented
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetUtilityPositionZ(double Position)
        {
            //_product.ToolHeads[_product.ActiveToolHead].ParkZDistance = Position; //Still needs to be implemented
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetHozzleStatus(bool value)
        {
            if (value)
                _product.ToolHeads[0].Heater.Enable();
            else
                _product.ToolHeads[0].Heater.Disable();
        }

        /// <summary>
        /// 
        /// </summary>
        public void Stop(HSE_AxisID axisId)
        {
            _product.StopAxis(axisId);
        }

        /// <summary>
        /// 
        /// </summary>
        public void Stop()
        {
            _product.StopAll();
        }

        /// <summary>
        /// 
        /// </summary>
        public void Utility(double ParkX, double ParkY)
        {
            //Need to ask iTexico about this
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void ZHomeCalibration()
        {
            //_product.StartHomeCalibration(); //Still needs to be implemented
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SelectFile(string FileName, string FileDirectory, bool Optimize = false)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetIR1Output(bool Output)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetIR1Temperature(double Temperature)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetIR2Temperature(double Temperature)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetJogDistance(double Distance)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetJogEDistance(double Distance)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetJogEVelocity(double Velocity)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetJogVelocity(double Velocity)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetJogZVelocity(double Velocity)
        {
            throw new NotImplementedException();
        }

        #endregion Set Values

    }
}