using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.StatesConfiguration;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.Agito.StateMachine.Extensions;
using Essentium3D.Framework.ModelLibrary.Printer;
using Essentium3D.Framework.ModelLibrary.Printer.Client;
using Essentium3D.Framework.ModelLibrary.Printer.Interface;
using Essentium3D.Framework.ModelLibrary.Printer.Optimizer;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Alarms;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Configuration;
using Essentium3D.ModelLibrary;
using Essentium3D.ModelLibrary.Printer.Enums;
using Essentium3D.ModelLibrary.Printer.PrinterHandler;
using Newtonsoft.Json;
using Stateless;
using Stateless.Graph;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.ModelLibrary.Printer.Client;
using JogDirection = Essentium3D.Agito.StateMachine.Enums.JogDirection;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using Newtonsoft.Json.Linq;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;

namespace Essentium3D.Agito.StateMachine.Process
{
    public partial class PrintProcess : IPrinterMethods
    {
        #region Fields

        protected StateMachine<MainState, MainTrigger> Machine;
        protected StateMachine<MainState, MainTrigger>.TriggerWithParameters<Tuple<HSE_AxisID, Directions>> JogDistTrigger;
        protected StateMachine<MainState, MainTrigger>.TriggerWithParameters<Tuple<HSE_AxisID, Directions>> JogVelTrigger;
        protected IIOBoardHandler _IOBoardHandler;
        private readonly IHseBase _product;
        public string UmlGraph => UmlDotGraph.Format(Machine.GetInfo());

        public event EventHandler PrinterStateChanged;

        private int intialNulls = 15;

        private double _bedStandbyTemp;
        private double _ir1StandbyTemp;
        private double _ir2StandbyTemp;

        private Queue<double> _rollingMeanExtruder0Velocity = new Queue<double>();
        private Queue<double> _rollingMeanExtruder1Velocity = new Queue<double>();

        // latch and clear edited values to prevent issues with bed map plots
        private bool _bedMapPointsWasEdited;
        private bool _bedMapResultWasEdited;
        private bool _safetyDoor;
        private bool _prevHozzle;

        private string _defaultPhat;

        private ManualResetEvent _doorLockAbort = new ManualResetEvent(false);

        public static object PauseLock = new object();

        #endregion Fields
        public MainState CurrentState { get; set; }

        // DefaultValues.json skeleton class to load defaults
        private class ThalesDefaults
        {
            public List<IDictionary<string, string>> Controller;
            public IDictionary<string, double> IOBoard;
            public IDictionary<string, double> DefaultPrinterParameters;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="product"></param>
        public PrintProcess(IHseBase product) : this(product, null) { }

        /// <summary>
        /// Constructor for IOBoard use
        /// </summary>
        /// <param name="product"></param>
        public PrintProcess(IHseBase product, IIOBoardHandler ioboard)
        {
            _IOBoardHandler = ioboard;
            _product = product;
            InitializeStateMachine();

            // load ioboard defaults from DefaultValues.json
            _defaultPhat = $"{ new FileInfo(System.Reflection.Assembly.GetExecutingAssembly().Location).Directory}\\DefaultValues.json";
            if (!File.Exists(_defaultPhat)) return;
            ThalesDefaults defaultConfig =
                JsonConvert.DeserializeObject<ThalesDefaults>(File.ReadAllText(_defaultPhat));
            _bedStandbyTemp =
                double.Parse(defaultConfig.Controller.First(p => p["Property"] == "BedTargetHmi")["Value"]);
            _ir1StandbyTemp =
                double.Parse(defaultConfig.Controller.First(p => p["Property"] == "Ir1TargetHmi")["Value"]);
            _ir2StandbyTemp =
                double.Parse(defaultConfig.Controller.First(p => p["Property"] == "Ir2TargetHmi")["Value"]);

        }

        /// <summary>
        /// Initialize State Machine by configuring each state with its related triggers
        /// </summary>
        private void InitializeStateMachine()
        {
            CurrentState = MainState.OFF;
            Machine = new StateMachine<MainState, MainTrigger>(() => CurrentState, s => CurrentState = s);
            JogDistTrigger = Machine.SetTriggerParameters<Tuple<HSE_AxisID, Directions>>(MainTrigger.JogDist);
            JogVelTrigger = Machine.SetTriggerParameters<Tuple<HSE_AxisID, Directions>>(MainTrigger.JogVel);

            ErrorHandlers.Configure(_product, Machine, this);
            OffStateConfiguration.Configure(_product, Machine);
            ConnectStateConfiguration.Configure(_product, Machine, this);
            ReadyStateConfiguration.Configure(_product, Machine);
            BedLevelStateConfiguration.Configure(_product, Machine);
            BedMappingStateConfiguration.Configure(_product, Machine);
            HomingStateConfiguration.Configure(_product, Machine);
            JogVelStateConfiguration.Configure(_product, Machine, JogVelTrigger);
            JogDistStateConfiguration.Configure(_product, Machine, JogDistTrigger);
            ParkingStateConfiguration.Configure(_product, Machine);
            RunningStateConfiguration.Configure(_product, Machine, _IOBoardHandler);
            RecoveryStateConfiguration.Configure(_product, Machine, this);
            StandbyStateConfiguration.Configure(_product, Machine, this, _IOBoardHandler);
            DoorOpenStateConfiguration.Configure(_product, Machine);
            StartedStateConfiguration.Configure(_product, Machine);
            StartedHomingStateConfiguration.Configure(_product, Machine);
            PausingStateConfiguration.Configure(_product, Machine);
            JogDistDoorOpenStateConfiguration.Configure(_product, Machine, JogDistTrigger);
            JogVelDoorOpenStateConfiguration.Configure(_product, Machine, JogVelTrigger);
            JogDistStartedStateConfiguration.Configure(_product, Machine, JogDistTrigger);
            JogVelStartedStateConfiguration.Configure(_product, Machine, JogVelTrigger);
            Machine.OnTransitioned(_OnTransitioned);
        }
        private static void _OnTransitioned(StateMachine<MainState, MainTrigger>.Transition obj)
        {
            Logger.WriteLine($"State Transition| Source:{obj.Source}| Trigger:{obj.Trigger} | Destination:{obj.Destination}");
        }

        /// <summary>
        /// Execute Trigger to change state machine
        /// </summary>
        /// <param name="trigger"></param>
        private void Fire(MainTrigger trigger) => Machine.Fire(trigger);

        public bool IsInState(MainState state) => Machine.IsInState(state);

        public bool CanFire(MainTrigger trigger) => Machine.CanFire(trigger);

        private class ProcessPackage
        {
            public MainState CurrentState { get; set; }
            public bool SafetyDoor { get; set; }
            public bool ABLDone { get; set; }
            public bool InitialHomeComplete { get; set; }
        }

        internal void ResetDoorOpenTask()
        {
            _doorLockAbort.Reset();
        }

        public void ToJson(string filename = "AgitoProcessStateSave.json")
        {
            ProcessPackage save = new ProcessPackage
            {
                CurrentState = CurrentState,
                SafetyDoor = _safetyDoor,
                ABLDone = BedLevelStateConfiguration.ABLDone,
                InitialHomeComplete = StartedHomingStateConfiguration.InitialHomeComplete
            };

            File.WriteAllText(filename, JsonConvert.SerializeObject(save));
        }

        public void FromJson(string filename = "AgitoProcessStateSave.json")
        {
            ProcessPackage restore = JsonConvert.DeserializeObject<ProcessPackage>(File.ReadAllText(filename));
            CurrentState = restore.CurrentState;
            _safetyDoor = restore.SafetyDoor;
            BedLevelStateConfiguration.ABLDone = restore.ABLDone;
            StartedHomingStateConfiguration.InitialHomeComplete = restore.InitialHomeComplete;
        }

        public bool CanRestoreJson(string filename = "AgitoProcessStateSave.json")
        {
            return File.Exists(filename) && ((HSE280iBase) _product).GoodStateFlag && (((_product as IHse280)?.IsSynchronized) ?? true);
        }

        public void DeleteJson(string filename = "AgitoProcessStateSave.json")
        {
            File.Delete(filename);
        }

        public IPrinterStatus GetStatus()
        {
            PrinterStatus im = new PrinterStatus();

            // kludge to latch HMI methods to display nicely
            if (intialNulls > 0)
            {
                intialNulls -= 1;
                return null;
            }

            if (!(IsInState(MainState.OFF) || IsInState(MainState.CONNECTING)))
            {
                im = (PrinterStatus)_product.GetStatus();
            }

            im.AbIndex = ((ABLPoints)((HSE280iBase)_product).ABLIndex);
            im.AutoBedLevelPoints = ((HSE280iBase)_product).ABLPoints.Clone();
            im.AutoBedLevelIterations = ((HSE280iBase)_product).ABLIterations.Clone();
            im.ProbeDistance = ((HSE280iBase)_product).ABLLastSample;
            im.ActiveAblDone = BedLevelStateConfiguration.ABLDone;
            im.ActiveTouchDone = DoorOpenStateConfiguration.ActiveTouchDone;

            // clear bed mapping edited flags after thales has seen them once
            if (((HSE280iBase)_product).BedMappingPoints.Edited)
            {
                if (_bedMapPointsWasEdited)
                {
                    ((HSE280iBase)_product).BedMappingPoints.Edited = false;
                }

                _bedMapPointsWasEdited = ((HSE280iBase)_product).BedMappingPoints.Edited;
            }

            if (((HSE280iBase)_product).BedMappingResults.Edited)
            {
                if (_bedMapResultWasEdited)
                {
                    ((HSE280iBase)_product).BedMappingResults.Edited = false;
                }

                _bedMapResultWasEdited = ((HSE280iBase)_product).BedMappingResults.Edited;
            }

            im.BedPlanarizationPoints = ((HSE280iBase)_product).BedMappingPoints.Clone();
            im.BedPlanarizationResult = ((HSE280iBase)_product).BedMappingResults.Clone();

            im.AxeZ2Status = AxesStatus.Synchronized_motion;
            im.AxeZ3Status = AxesStatus.Synchronized_motion;
            im.PrintFile = _product.FileName;
            im.PrintFileDirectory = _product.FileDirectory;
            im.Progress = _product.PrintProgress;
            im.IR2Valid = true;

            if (im.PrinterParameters != null)
            {
                im.PrinterParameters.StandByTempetureBed = _bedStandbyTemp;
                im.PrinterParameters.StandByTempetureIR1 = _ir1StandbyTemp;
                im.PrinterParameters.StandByTempetureIR2 = _ir2StandbyTemp;
            }

            im.BedTarget = _bedStandbyTemp;
            im.Ir1Target = _ir1StandbyTemp;
            im.Ir2Target = _ir2StandbyTemp;

            if (_product.IsHse280())
            {
                var product280 = _product as IHse280;
                im.VacuumError = product280.VacuumBedStatus.Value && product280.PressureSensorStatus.Value;
                im.VacuumOnOff = product280.VacuumBedStatus.Value;
                im.lightOnOff = product280.BuildVolumeLightsStatus[0].Value && product280.BuildVolumeLightsStatus[1].Value;
            }
            else
            {
                var product240 = _product as IHse240;
                im.VacuumError = false;
                im.VacuumOnOff = true;
                im.lightOnOff = true; // TODO: check 240 BVL situation
            }
            
            im.EnableTopo = _product.IsConnected && _product.TopoEnable == TopoState.Enabled;

            im.SubStatus = null;

            im.SafetyDoor = _safetyDoor;

            im.Warnings = _product.ToolHeadAlarmsList.Any(t => t.isJammed);
            im.Axe4Warnings = _product.ToolHeadAlarmsList.Any(t => t.isJammed) ? AxesErrorEnum.Position_following_error : 0;

            im.PauseReady = RunningStateConfiguration.PauseReady;
            im.PrintReady = false;

            im.HozzleCte = (_product.ToolHeads[_product.ActiveToolHeadId] as AgitoToolhead280).HozzleCTE_Num / (_product.ToolHeads[_product.ActiveToolHeadId] as AgitoToolhead280).HozzleCTE_Den;
            im.ZDisipationPos = _product.TopoDisipationDistance;

            // implement a rolling mean to smooth out extruder velocity curve
            if (im.TrendVelocityE != null)
            {
                if (_product.CurrentToolHead.ID == HSE_ToolHeadID.T0)
                {
                    _rollingMeanExtruder0Velocity.Enqueue(im.TrendVelocityE.Value);
                    if (_rollingMeanExtruder0Velocity.Count > 5)
                    {
                        _rollingMeanExtruder0Velocity.Dequeue();
                    }

                    im.TrendVelocityE.Value = _rollingMeanExtruder0Velocity.Sum() / _rollingMeanExtruder0Velocity.Count;
                }
                else if (_product.CurrentToolHead.ID == HSE_ToolHeadID.T1)
                {
                    _rollingMeanExtruder1Velocity.Enqueue(im.TrendVelocityE.Value);
                    if (_rollingMeanExtruder1Velocity.Count > 5)
                    {
                        _rollingMeanExtruder1Velocity.Dequeue();
                    }

                    im.TrendVelocityE.Value = _rollingMeanExtruder1Velocity.Sum() / _rollingMeanExtruder1Velocity.Count;
                }
            }

            if (((HSE280iBase)_product).IsChecking)
            {
                im.Hozzle = _prevHozzle;
            }

            switch (CurrentState)
            {
                case MainState.RUNNING:
                    TimeTrackerSingleton.Instance.RunningPrinting();
                    im.Status = StateEnum.ST_RUNNING;
                    im.BedRequest = RunningStateConfiguration.ThalesBedRequestToggle;
                    im.BedTarget = RunningStateConfiguration.ThalesBedTarget;
                    im.Ir1Request = RunningStateConfiguration.ThalesIR1RequestToggle;
                    im.Ir1Target = RunningStateConfiguration.ThalesIR1Target;
                    im.Ir2Request = RunningStateConfiguration.ThalesIR2RequestToggle;
                    im.Ir2Target = RunningStateConfiguration.ThalesIR2Target;
                    im.FlashFuseRequest = RunningStateConfiguration.ThalesFFRequestToggle;
                    im.FlashFuseTarget = RunningStateConfiguration.ThalesFFTarget;
                    im.FlashFusePotTarget = RunningStateConfiguration.ThalesFFPotTarget;
                    break;
                case MainState.JOGGING_DIST_STARTED:
                    im.Status = StateEnum.ST_STARTED;
                    im.SubStatus = (ushort)ReadyStatusEnum.ST_JOG_DIST;
                    break;
                case MainState.JOGGING_VEL_STARTED:
                    im.Status = StateEnum.ST_STARTED;
                    im.SubStatus = (ushort)ReadyStatusEnum.ST_JOG_VEL;
                    break;
                case MainState.STARTED:
                    im.Status = StartedStateConfiguration.StartupComplete ? StateEnum.ST_STARTED : StateEnum.ST_STARTING;
                    break;
                case MainState.JOGGING_DIST_DOOR_OPEN:
                    im.Status = StateEnum.ST_OPENED_DOOR;
                    im.SubStatus = (ushort)ReadyStatusEnum.ST_JOG_DIST;
                    break;
                case MainState.JOGGING_VEL_DOOR_OPEN:
                    im.Status = StateEnum.ST_OPENED_DOOR;
                    im.SubStatus = (ushort)ReadyStatusEnum.ST_JOG_VEL;
                    break;
                case MainState.DOOR_OPEN:
                    im.Status = StateEnum.ST_OPENED_DOOR;
                    if (_product.ToolHeads[0].X.IsInMotion || _product.ToolHeads[0].Y.IsInMotion ||
                        _product.ToolHeads[1].X.IsInMotion || _product.ToolHeads[1].Y.IsInMotion ||
                        _product.ToolHeads[0].Z.IsInMotion)
                    {
                        im.SubStatus = (ushort)ReadyStatusEnum.ST_PARK;
                    }
                    else
                    {
                        im.SubStatus = (ushort)ReadyStatusEnum.ST_STANDBY;
                    }
                    break;
                case MainState.HOMING:
                case MainState.STARTED_HOMING:
                    im.Status = StateEnum.ST_HOMING;
                    break;
                case MainState.RECOVER:
                    im.Error.Id = (int)_product.Events;
                    im.Error.Description = _product.EventMessage;
                    im.Status = StateEnum.ST_RECOVERY;
                    break;
                case MainState.BED_LEVELING:
                    im.Status = StateEnum.ST_READY;
                    im.SubStatus = (ushort)ReadyStatusEnum.ST_AUTOBED;
                    break;
                case MainState.BED_MAPPING:
                    im.Status = StateEnum.ST_READY;
                    im.SubStatus = (ushort)ReadyStatusEnum.ST_BEDPLANE;
                    break;
                case MainState.OFF:
                    im.Status = StateEnum.ST_OFF;
                    break;
                case MainState.CONNECTING:
                    im.Status = StateEnum.ST_STARTING;
                    break;
                case MainState.PAUSING:
                    im.Status = StateEnum.ST_STOPPING;
                    break;
                case MainState.JOGGING_DIST:
                    im.Status = StateEnum.ST_READY;
                    im.SubStatus = (ushort)ReadyStatusEnum.ST_JOG_DIST;
                    break;
                case MainState.JOGGING_VEL:
                    im.Status = StateEnum.ST_READY;
                    im.SubStatus = (ushort)ReadyStatusEnum.ST_JOG_VEL;
                    break;
                case MainState.PARKING:
                    im.Status = StateEnum.ST_READY;
                    im.SubStatus = (ushort)ReadyStatusEnum.ST_PARK;
                    break;
                default:
                    im.PrintReady = true;
                    im.Status = StateEnum.ST_READY;
                    im.SubStatus = (ushort)ReadyStatusEnum.ST_STANDBY;
                    break;
            }

            _prevHozzle = im.Hozzle ?? false;

            return im;
        }

        /// <summary>
        ///
        /// </summary>
        public void SetActiveToolHead(int toolheadIndex)
        {
            if (toolheadIndex < _product.ToolHeads.Count)
            {
                _product.ActiveToolHeadId = toolheadIndex;

                List<double[]> results = toolheadIndex == 0 ? _product.BedMapResults.BedMapResultsT0 : _product.BedMapResults.BedMapResultsT1;

                // load existing planarization plot
                if (results == null) return;
                _bedMapResultWasEdited = false; // kludge to reset latch if double called
                ((HSE280iBase)_product).BedMappingResults.Values.Clear();
                foreach (double[] t in results)
                {
                    ((HSE280iBase)_product).BedMappingResults.Values.Add(new Point3D()
                    {
                        X = t[0],
                        Y = t[1],
                        Z = t[2]
                    });
                }

                ((HSE280iBase)_product).BedMappingResults.Edited = true;
            }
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
            if (Machine.IsInState(MainState.READY))
            {
                BedLevel();
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void BedPlanarization()
        {
            Fire(MainTrigger.BedMap);
        }

        /// <summary>
        ///
        /// </summary>
        public void CalculateAutoBedLevelPoints()
        {
            //Need to ask iTexico about this
            //throw new NotImplementedException();
        }

        /// <summary>
        ///
        /// </summary>
        public void CalculateBedPlanarizationPoints()
        {
            //Need to ask iTexico about this
            //throw new NotImplementedException();
        }

        /// <summary>
        ///
        /// </summary>
        public void CloseDoor(bool Polarity)
        {
            _IOBoardHandler.CloseDoor(Polarity);
            _safetyDoor = false;
        }

        /// <summary>
        /// Is meant to end utility mode AND exit recovery
        /// </summary>
        public void EndUtilityMode()
        {
            Logger.WriteLine("EndUtilityMode");
            _doorLockAbort.Set();
            _product.DisableEvents |= HSE_Events.SYNC_AXES_ERROR;
            if (IsInState(MainState.DOOR_OPEN) || IsInState(MainState.RECOVER))
            {
                Logger.WriteLine("EndUtilityMode in correct state");

                Task.Run(() =>
                {
                    _product.ResetLatchedErrors();

                    if (_product.ControllerAlarmList.Any(p =>
                        p.ControllerErrorCode == HSE_ControllerErrorCodes.USER_PROGRAM_ERROR))
                    {
                        (_product as IAgitoProduct)?.ResetControllerPrograms();

                        Thread.Sleep(6500);
                    }

                    while (_product.ToolHeadAlarmsList.Any(t =>
                    {
                        AgitoToolHeadAlarms th = (AgitoToolHeadAlarms)t;
                        return (th.StatRegE.Value.HasFlag(StatReg.MIN_VBUS) ||
                                th.StatRegH.Value.HasFlag(StatReg.MIN_VBUS) ||
                                th.StatRegX.Value.HasFlag(StatReg.MIN_VBUS) ||
                                th.StatRegY.Value.HasFlag(StatReg.MIN_VBUS) ||
                                th.StatRegZ.Value.HasFlag(StatReg.MIN_VBUS));
                    }))
                    {

                        Logger.WriteLine("DoorOpen Check");

                        if(!_doorLockAbort.WaitOne(500))
                        {
                            Fire(MainTrigger.CriticalError);
                            return;
                        }
                    }

                    Thread.Sleep(1000);

                    _product.ResetLatchedErrors();

                    if (StartedHomingStateConfiguration.InitialHomeComplete)
                    {
                        Fire(MainTrigger.GoToReady);
                    }
                    else
                    {
                        Fire(MainTrigger.Start);
                    }
                });
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void GoToOpenDoor()
        {
            Fire(MainTrigger.DoorOpen);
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
                    _product.CurrentToolHead.Heater.Enable();
                }
                else
                {
                    _product.CurrentToolHead.Heater.Disable();
                }
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void InitialExecution()
        {
            //Need to ask iTexico
            //throw new NotImplementedException();
        }

        /// <summary>
        ///
        /// </summary>
        public void LayerCorrection(double amount, bool positive)
        {
            _product.CurrentToolHead.Z.Disable();
            double currentZPosition = _product.ToolHeads[0].Z.Position; // in case we shift after disable, read position after
            if (positive)
            {
                _product.CurrentToolHead.Z.SetPosition(currentZPosition + amount);
            }
            else
            {
                _product.CurrentToolHead.Z.SetPosition(currentZPosition - amount);
            }
            _product.CurrentToolHead.Z.Enable();
        }

        public void LayerCorrection(bool positive)
        {
            LayerCorrection(0.05, positive);
        }

        //Part of the IOBoard functionality
        /// <summary>
        ///
        /// </summary>
        public void OpenDoor(bool Polarity)
        {
            _safetyDoor = true;
            _IOBoardHandler.OpenDoor(Polarity);
        }

        /// <summary>
        ///
        /// </summary>
        async public void Pause()
        {
            await Task.Run(() =>
            {
                lock (PauseLock)
                {
                    Fire(MainTrigger.Pause);
                }
            });
        }

        /// <summary>
        ///
        /// </summary>
        public void RecoverBedLevel()
        {
            //_product.RecoverBedLevel(); //Still needs to be implemented
            //throw new NotImplementedException();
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
            if (Machine.IsInState(MainState.RECOVER))
            {
                Task.Run(() => Fire(MainTrigger.GoToReady));
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void ResetController()
        {
        }

        /// <summary>
        ///
        /// </summary>
        public void ResetWarning()
        {
            _product.ResetLatchedErrors();
        }

        /// <summary>
        ///
        /// </summary>
        public void Resume()
        {
            TimeTrackerSingleton.Instance.Resume();
            Fire(MainTrigger.Resume);
        }

        /// <summary>
        ///
        /// </summary>
        public void SelectFile(string fileName, string fileDirectory, bool Optimize = false)
        {
            if (Machine.IsInState(MainState.READY))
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
            _IOBoardHandler.SetBedOutput(Output);
        }

        /// <summary>
        ///
        /// </summary>
        public void SetBedTemperature(double Temperature)
        {
            _IOBoardHandler.SetBedTemperature(Temperature);
            // TODO: Updated controller when mcodes implemented
        }

        /// <summary>
        ///
        /// </summary>
        public void SetExtrucionCompensation(double Compensation)
        {
            _product.CurrentToolHead.Extruder.KValue = Compensation;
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

        /// <summary>
        ///
        /// </summary>
        public void SetHozzleRefTemp(double temp) => _product.CurrentToolHead.Heater.SetTemp(temp);

        /// <summary>
        ///
        /// </summary>
        public void SetHozzleTargetTemp(double temp)
        {
            if (!(CurrentState == MainState.OFF || CurrentState == MainState.CONNECTING || CurrentState == MainState.RECOVER))
            {
                _product.CurrentToolHead.Heater.SetTemp(temp);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Jog(int jog, bool ContinueMovement)
        {
            HSE_AxisID axisIdX = _product.ActiveToolHeadId == 0 ? HSE_AxisID.X0 : HSE_AxisID.X1;
            HSE_AxisID axisIdY = _product.ActiveToolHeadId == 0 ? HSE_AxisID.Y0 : HSE_AxisID.Y1;
            HSE_AxisID axisIdE = _product.ActiveToolHeadId == 0 ? HSE_AxisID.E0 : HSE_AxisID.E1;
            HSE_AxisID axisIdZ = HSE_AxisID.Z1;

            HSE_AxisID axisId = axisIdX;

            bool IsStay = false;
            JogType jogType = JogType.DISTANCE;
            Directions direction = Directions.POSITIVE;

            switch ((JogDirection)jog)
            {
                case JogDirection.XPlus:
                    axisId = axisIdX;
                    jogType = JogType.DISTANCE;
                    direction = Directions.POSITIVE;
                    break;

                case JogDirection.XLess:
                    axisId = axisIdX;
                    jogType = JogType.DISTANCE;
                    direction = Directions.NEGATIVE;
                    break;

                case JogDirection.YPlus:
                    axisId = axisIdY;
                    jogType = JogType.DISTANCE;
                    direction = Directions.POSITIVE;
                    break;

                case JogDirection.YLess:
                    axisId = axisIdY;
                    jogType = JogType.DISTANCE;
                    direction = Directions.NEGATIVE;
                    break;

                case JogDirection.BedUp:
                    axisId = axisIdZ;
                    jogType = JogType.DISTANCE;
                    direction = Directions.NEGATIVE;
                    break;

                case JogDirection.BedDown:
                    axisId = axisIdZ;
                    jogType = JogType.DISTANCE;
                    direction = Directions.POSITIVE;
                    break;

                case JogDirection.RetractE:
                    axisId = axisIdE;
                    jogType = JogType.DISTANCE;
                    direction = Directions.NEGATIVE;
                    break;

                case JogDirection.Extrude:
                    axisId = axisIdE;
                    jogType = JogType.DISTANCE;
                    direction = Directions.POSITIVE;
                    break;

                case JogDirection.StayXPlus:
                    axisId = axisIdX;
                    IsStay = true;
                    jogType = JogType.VELOCITY;
                    direction = Directions.POSITIVE;
                    break;

                case JogDirection.StayXLess:
                    axisId = axisIdX;
                    IsStay = true;
                    jogType = JogType.VELOCITY;
                    direction = Directions.NEGATIVE;
                    break;

                case JogDirection.StayYPlus:
                    axisId = axisIdY;
                    IsStay = true;
                    jogType = JogType.VELOCITY;
                    direction = Directions.POSITIVE;
                    break;

                case JogDirection.StayYLess:
                    axisId = axisIdY;
                    IsStay = true;
                    jogType = JogType.VELOCITY;
                    direction = Directions.NEGATIVE;
                    break;

                case JogDirection.StayBedUp:
                    axisId = axisIdZ;
                    IsStay = true;
                    jogType = JogType.VELOCITY;
                    direction = Directions.NEGATIVE;
                    break;

                case JogDirection.StayBedDown:
                    axisId = axisIdZ;
                    IsStay = true;
                    jogType = JogType.VELOCITY;
                    direction = Directions.POSITIVE;
                    break;

                case JogDirection.StayRetractE:
                    axisId = axisIdE;
                    IsStay = true;
                    jogType = JogType.VELOCITY;
                    direction = Directions.NEGATIVE;
                    JogExtruderHelper();
                    break;

                case JogDirection.StayExtrude:
                    axisId = axisIdE;
                    IsStay = true;
                    jogType = JogType.VELOCITY;
                    direction = Directions.POSITIVE;
                    JogExtruderHelper();
                    break;
            }

            if (IsStay && !ContinueMovement)
            {
                if (IsInState(MainState.JOGGING_VEL) || IsInState(MainState.JOGGING_VEL))
                {
                    Halt();
                }
                else
                {
                    _product.StopAll();
                }
            }
            else
            {
                Jog(axisId, jogType, direction);
            }
        }

        // small helper method to turn off, set postion to 0, then turn it back on the active extruder to avoid build up of postion error
        private void JogExtruderHelper()
        {
            _product.CurrentToolHead.Extruder.Disable();
            _product.CurrentToolHead.Extruder.SetPosition(0);
            _product.CurrentToolHead.Extruder.Enable();
        }

        /// <summary>
        ///
        /// </summary>
        public void SetJogVelocity(double velocity) => _product.SetXYSpeed(velocity);

        /// <summary>
        ///
        /// </summary>
        public void SetJogZVelocity(double velocity) => _product.SetZSpeed(velocity);

        /// <summary>
        ///
        /// </summary>
        public void SetJogEVelocity(double velocity) => _product.SetESpeed(velocity);

        /// <summary>
        ///
        /// </summary>
        public void SetJogDistance(double distance)
        { 
            _product.SetXYDistance(distance);
            _product.SetZDistance(distance);
        } // because thales wants everything under one distance method

        /// <summary>
        ///
        /// </summary>
        public void SetJogZDistance(double distance) => _product.SetZDistance(distance);

        /// <summary>
        ///
        /// </summary>
        public void SetJogEDistance(double distance) => _product.SetEDistance(distance);

        /// <summary>
        ///
        /// </summary>
        public void SetOverride(double percentage)
        {
            // TODO: Check about this on 240, should be there too
            (_product as IHse280).FeedrateOverride = (int)percentage; //need to do some testing to figure out how to handle this cast properly
        }

        /// <summary>
        ///
        /// </summary>
        public void SetPartFan(bool enable)
        {
            _product.CurrentToolHead.PartFan.Enable = enable;
        }

        /// <summary>
        ///
        /// </summary>
        public void SetPartFanDuty(double percentage)
        {
            _product.CurrentToolHead.PartFan.DutyCycle = (int)Math.Round(percentage);
        }

        /// <summary>
        /// Controls slow sleep ABL on AMC, unused in AGITO
        /// </summary>
        public void SetSpeedMode()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        ///
        /// </summary>
        public void SetStandByTempetureH1(double Temp)
        {
            Logger.WriteLine("SetStandByTempetureH1");
            _product.CurrentToolHead.Heater.SetTemp(Temp);
            (_product as IHse280)?.SetStandbyTemp(Temp); // TODO: Check for extension way to do standby temps better
            (_product as HSE280iBase)?.SaveStandbyTemp(Temp);
        }

        /// <summary>
        ///
        /// </summary>
        public void SetStandByTempetureBed(double Temp)
        {
            Logger.WriteLine("SetStandByTempetureBed");
            _IOBoardHandler.SetBedTemperature(Temp);
            _bedStandbyTemp = Temp;
        }

        /// <summary>
        ///
        /// </summary>
        public void SetStandByTempetureIR1(double Temp)
        {
            Logger.WriteLine("SetStandByTempetureIR1");
            _IOBoardHandler.SetIR1Temperature(Temp);
            _ir1StandbyTemp = Temp;
        }

        /// <summary>
        ///
        /// </summary>
        public void SetStandByTempetureIR2(double Temp)
        {
            Logger.WriteLine("SetStandByTempetureIR2");
            _IOBoardHandler.SetIR2Temperature(Temp);
            _ir2StandbyTemp = Temp;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="position"></param>
        public void SetParkPositionX(double position)
        {
            SetParkPositionX(position, ParkOptions.Purge);
        }

        /// <summary>
        ///
        /// </summary>
        public void SetParkPositionX(double Position, ParkOptions parkOptions = ParkOptions.Purge)
        {
            _product.CurrentToolHead.ParkParameters[parkOptions][(int)ParkArgs.X] = Position;
            (_product as HSE280iBase)?.SavePark();
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="position"></param>
        public void SetParkPositionY(double position)
        {
            SetParkPositionY(position, ParkOptions.Purge);
        }

        /// <summary>
        ///
        /// </summary>
        public void SetParkPositionY(double Position, ParkOptions parkOptions = ParkOptions.Purge)
        {
            _product.CurrentToolHead.ParkParameters[parkOptions][(int)ParkArgs.Y] = Position;
            (_product as HSE280iBase)?.SavePark();
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="position"></param>
        public void SetParkPositionZ(double position)
        {
            SetParkPositionZ(position, ParkOptions.Purge);
        }

        /// <summary>
        ///
        /// </summary>
        public void SetParkPositionZ(double Position, ParkOptions parkOptions = ParkOptions.Purge)
        {
            _product.CurrentToolHead.ParkParameters[parkOptions][(int)ParkArgs.Z] = Position;
            (_product as HSE280iBase)?.SavePark();
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="position"></param>
        public void SetParkPositionE(double position)
        {
            SetParkPositionE(position, ParkOptions.Purge);
        }

        /// <summary>
        ///
        /// </summary>
        public void SetParkPositionE(double Position, ParkOptions parkOptions = ParkOptions.Purge)
        {
            _product.CurrentToolHead.ParkParameters[parkOptions][(int)ParkArgs.E] = Position;
            (_product as HSE280iBase)?.SavePark();
        }

        /// <summary>
        ///
        /// </summary>
        public void SetUtilityPositionX(double Position)
        {
            SetParkPositionX(Position, ParkOptions.Door);
        }

        /// <summary>
        ///
        /// </summary>
        public void SetUtilityPositionY(double Position)
        {
            SetParkPositionY(Position, ParkOptions.Door);
        }

        /// <summary>
        ///
        /// </summary>
        public void SetUtilityPositionZ(double Position)
        {
            SetParkPositionZ(Position, ParkOptions.Door);
        }

        /// <summary>
        ///
        /// </summary>
        public void SetTriggerDistance(double Distance)
        {
            _product.CurrentToolHead.TriggerDistance = Distance;
            _product.CurrentToolHead.Configuration.TriggerDistance = Distance;

            // serialize JSON directly to a file
            string toolheadParamsPath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}{HSEFilePaths.AGITO_FOLDER}T{(int)_product.ActiveToolHeadId}.json";
            File.WriteAllText(toolheadParamsPath, JsonConvert.SerializeObject(_product.CurrentToolHead.Configuration, Formatting.Indented));
        }

        /// <summary>
        ///
        /// </summary>
        public void Stop()
        {
            if (!(CurrentState == MainState.OFF || CurrentState == MainState.RECOVER || CurrentState == MainState.CONNECTING))
            {
                _product.StopAll();
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Utility(double ParkX, double ParkY)
        {
            Logger.WriteLine("Utility Exit");
            _doorLockAbort.Set();
            if (IsInState(MainState.DOOR_OPEN) || IsInState(MainState.RECOVER))
            {
                Logger.WriteLine("Utility Exit in correct state");

                Task.Run(() =>
                {
                    while (_product.ToolHeadAlarmsList.Any(t =>
                    {
                        AgitoToolHeadAlarms th = (AgitoToolHeadAlarms)t;
                        return (th.StatRegE.Value.HasFlag(StatReg.MIN_VBUS) ||
                                th.StatRegH.Value.HasFlag(StatReg.MIN_VBUS) ||
                                th.StatRegX.Value.HasFlag(StatReg.MIN_VBUS) ||
                                th.StatRegY.Value.HasFlag(StatReg.MIN_VBUS) ||
                                th.StatRegZ.Value.HasFlag(StatReg.MIN_VBUS));
                    }))
                    {
                        Logger.WriteLine("DoorOpen Check");
                        if (_product.IsAborted)
                        {
                            return;
                        }

                        if (!_doorLockAbort.WaitOne(500))
                        {
                            Fire(MainTrigger.CriticalError);
                            return;
                        }
                    }

                    if (_product.IsAborted)
                    {
                        return;
                    }

                    Fire(MainTrigger.GoToReady);
                });
            }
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
        public void SetIR1Output(bool Output)
        {
            _IOBoardHandler.SetIR1Output(Output, (PrinterStatus)GetStatus());
            _IOBoardHandler.SetIR2Output(Output);
        }

        /// <summary>
        ///
        /// </summary>
        public void SetIR1Temperature(double Temperature)
        {
            _IOBoardHandler.SetIR1Temperature(Temperature);
        }

        /// <summary>
        ///
        /// </summary>
        public void SetIR2Temperature(double Temperature)
        {
            _IOBoardHandler.SetIR2Temperature(Temperature);
        }

        public void Lights(bool Enable)
        {
            // TODO: check 240 BVL stuff
            (_product as IHse280)?.BuildVolumeLights[0].Set(Enable);
            (_product as IHse280)?.BuildVolumeLights[1].Set(Enable);
        }

        public void Vacuum(bool Enable)
        {
            (_product as IHse280)?.VacuumBed.Set(Enable);
        }

        public void Start(List<IrConfiguration> irConfiguration, List<FFConfiguration> fFConfigurations)
        {
            TimeTrackerSingleton.Instance.Start();
            Start();
        }

        public void FilamentBufferState(bool value)
        {
            _IOBoardHandler.SetFilamentBufferState(value);
        }

        public void EnableTopo(bool value)
        {
            _product.TopoEnable = value ? TopoState.Enabled : TopoState.Disabled;
        }

        public void SetFirstLayerOffset(double value)
        {
            throw new NotImplementedException();
        }

        public void SetDecayHeight(double value)
        {
            _product.TopoDisipationDistance = value;
            _product.BedMappingParameters.ZTopoDisipationPosition = value;

            // serialize JSON directly to a file
            string paramsPath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}{HSEFileNames.BED_MAPPING_PARAMS}";
            File.WriteAllText(paramsPath, JsonConvert.SerializeObject(_product.BedMappingParameters, Formatting.Indented));

            // serialize JSON directly to a file
            string configPath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}{HSEFileNames.BED_MAPPING_PARAMS}";

            BedMappingParametersType config = JsonConvert.DeserializeObject<BedMappingParametersType>(File.ReadAllText(configPath));

            config.ZTopoDisipationPosition = value;

            File.WriteAllText(configPath, JsonConvert.SerializeObject(config, Formatting.Indented));
        }

        public void SetHozzleCTE(double value)
        {
            (_product.ToolHeads[_product.ActiveToolHeadId] as AgitoToolhead280).HozzleCTE_Den = 10000;
            (_product.ToolHeads[_product.ActiveToolHeadId] as AgitoToolhead280).HozzleCTE_Num = (int)(value * 10000);

            // serialize JSON directly to a file
            string configPath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.AGITO_FOLDER}{(_product.ActiveToolHeadId == 0 ? HSEFileNames.TOOLHEAD_0 : HSEFileNames.TOOLHEAD_1)}";

            ToolHeadParametersType toolHeadConfig = JsonConvert.DeserializeObject<ToolHeadParametersType>(File.ReadAllText(configPath));

            toolHeadConfig.Hozzle_CTE_Den = (_product.ToolHeads[_product.ActiveToolHeadId] as AgitoToolhead280).HozzleCTE_Den;
            toolHeadConfig.Hozzle_CTE_Num = (_product.ToolHeads[_product.ActiveToolHeadId] as AgitoToolhead280).HozzleCTE_Num;

            File.WriteAllText(configPath, JsonConvert.SerializeObject(toolHeadConfig, Formatting.Indented));
        }

        public void ForceNewZPosition(double value)
        {
            var z = _product.CurrentToolHead.Z;
            z.Disable();
            z.SetPosition(value);
            z.Enable();
        }

        public void TurnHeatersOff()
        {
            _IOBoardHandler.TurnHeatersOff(GetStatus());
        }

        public void DisconnectIOBoard()
        {
            _IOBoardHandler.Disconnect();
        }

        /// <summary>
        /// Return an integer indicating the current jams hozzles
        /// </summary>
        /// <returns>-1 if not jammed, 0 if T0, 1 if T1, 2 if both</returns>
        public int IsExtruderJammed()
        {
            bool e0Jammed = _product.ToolHeadAlarmsList[0].isJammed;
            bool e1Jammed = _product.ToolHeadAlarmsList[1].isJammed;

            switch (e0Jammed)
            {
                case false when !e1Jammed:
                    return -1;
                case true when !e1Jammed:
                    return 0;
                case false when e1Jammed:
                    return 1;
                case true when e1Jammed:
                    return 2;
            }

            return -1;
        }

        /// <summary>
        /// Enable or disable the heater of the specified toolhead
        /// </summary>
        /// <param name="Enable"></param>
        /// <param name="Toolhead"></param>
        public void Hozzle(bool Enable, int Toolhead)
        {
            if (!(CurrentState == MainState.OFF || CurrentState == MainState.CONNECTING || CurrentState == MainState.RUNNING || CurrentState == MainState.RECOVER))
            {
                if (Enable)
                {
                    _product.ToolHeads[Toolhead].Heater.Enable();
                }
                else
                {
                    _product.ToolHeads[Toolhead].Heater.Disable();
                }
            }
        }

        /// <summary>
        /// Initiate a wipe motion on the current toolhead
        /// </summary>
        public void Wipe()
        {
            if (CurrentState == MainState.STANDBY)
            {
                (_product as HSE280iBase)?.Wipe((int)_product.CurrentToolHead.ID);
            }
        }
    }
}
