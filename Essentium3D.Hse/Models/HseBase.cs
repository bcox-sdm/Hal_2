using Common.Events;
using Common.GatedEvents;
using CommonNet6.Interfaces;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Interfaces.Monitors;
using Essentium3D.Hse.Interfaces.Settings;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Internal.Domain.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Logger = Essentium3D.Agito.Domain.Utilities.Logger;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// This a basic HSE machine, singe head
    /// The machine is based on an AgitoCNCMachine and implements IHse
    /// Builder Pattern is used to create an hse product
    /// </summary>
    public abstract class HseBase : AgitoCncMachineBase, IBuilder, IHseBase
    {
        //TODO: Is Possible IMachineCalibration is needed on this class to share on Hse280 and Hse240, need to check methods for redundant code

        #region Members
        //protected HseToolheadBase CurrentToolHead => ToolHeads[ActiveToolHeadId];
        protected ManualResetEvent _mre = new ManualResetEvent(true);
        //protected List<HseToolheadBase> _toolHeads = new List<HseToolheadBase>(); //TODOL Replace with unbox of ToolHeads as HseToolHeadBase

        #endregion Members

        #region Constructor

        public HseBase()
        {
            var EventContainers = new List<Type>() { typeof(CommonEvents) };
            MachineMaker = new InitEventProcessor("HseBase", EventContainers);

            GatedEventBase.Subscribe(CommonEvents.PrinterState, PrinterStateHandler);
            GatedEventBase.Subscribe(CommonEvents.ResetEventLatch, ResetEventLatchHandler);
            GatedEventBase.Subscribe(CommonEvents.Terminate, TerminateHandler);
            GatedEventBase.Subscribe(CommonEvents.TerminateMachine, TerminateMachineHandler);
        }

        #endregion Constructor

        #region EventsCommunication

        protected MainState PrinterState = MainState.INITIALIZING;

        private void PrinterStateHandler(IDescribe Sender, GatedEventBase ThisEvent, PrinterStateArgs Args)
        {
            PrinterState = Args.PrinterState;
        }

        protected void ResetEventLatchHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            ReportedEvents = HseEvents.NO_EVENT;
        }
        protected void TerminateHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            System.Diagnostics.Debug.WriteLine($"HseBase TerminateHandler, Sender: {Sender.Describe()}");
            Disconnect();
            System.Diagnostics.Debug.WriteLine($"HseBase TerminateHandler Finished Disconnect");
        }
        protected void TerminateMachineHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            System.Diagnostics.Debug.WriteLine($"HseBase TerminateMachineHandler, Sender: {Sender.Describe()}");
            MachineMaker.Shutdown(false);
            System.Diagnostics.Debug.WriteLine($"HseBase TerminateMachineHandler Finished");
        }


        #endregion EventsCommunication

        #region IBuilder
        /// <summary>
        /// Calls the build sequence to configure the product from the configuration files
        /// </summary>
        public void Build()
        {
            try
            {
                // JJF -- wrap in try/catch just for debugging 
                CreateParameters();
                CreateCommunicationPorts();
                CreateAxes();
                CreateAxesList();
                CreateControllers();
                CreateCncAxes();
                CreatePeripherals();
                CreateToolHead();
                CreateGcodes();
                CreateStatus();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// Method to load the Messenger modules
        /// </summary>
        public abstract void CreateCommunicationPorts();

        /// <summary>
        /// Method to load the axis parameters and link them to the messenger
        /// </summary>
        public abstract void CreateAxes();

        /// <summary>
        /// Populates the lists of axes: Controller#Axes, MainAxes, SynchronizedAxes, Heaters and Extruders.
        /// </summary>
        public abstract void CreateAxesList();

        /// <summary>
        /// Create controllers using the axes lists, registers and messenger components
        /// </summary>
        public abstract void CreateControllers();

        /// <summary>
        /// Create CNC axes: E0, H0
        /// </summary>
        public abstract void CreateCncAxes();

        /// <summary>
        /// Create Toolhead using Axis and CNCAxes
        /// </summary>
        public abstract void CreateToolHead();
        /// <summary>
        /// Create peripherals.
        /// </summary>
        public abstract void CreatePeripherals();
        /// <summary>
        /// Method to load high level configurations (cnc, machine, product, calibration, etc)
        /// </summary>
        public abstract void CreateParameters();
        public virtual void CreateGcodes()
        {
            Codes = new Dictionary<string, ICode>();

            // ------- Create Gcodes --------------//
            // Create insances of base gcode classes
            var G4 = new Gcode4();
            var G28 = new Gcode28();
            var G92 = new Gcode92();
            // Add base gcodes to dictionary
            Codes.Add("G4", G4);
            Codes.Add("G28", G28);
            Codes.Add("G92", G92);

            // ------- Create Mcodes --------------//
            // Create insances of base mcode classes
            var M104 = new Mcode104(ToolHeads);
            var M106 = new Mcode106(ToolHeads);
            var M109 = new Mcode109();
            var M140 = new Mcode140();
            var M141 = new Mcode141();
            var M190 = new Mcode190();
            var M191 = new Mcode191();
            var M205 = new Mcode205();
            var M400 = new Mcode400(ToolHeads.ToList<IToolhead>());
            var M420 = new Mcode420();
            var M900 = new Mcode900();
            // Add base mcodes to dictionary
            Codes.Add("M104", M104);
            Codes.Add("M106", M106);
            Codes.Add("M109", M109);
            Codes.Add("M140", M140);
            Codes.Add("M141", M141);
            Codes.Add("M190", M190);
            Codes.Add("M191", M191);
            Codes.Add("M205", M205);
            Codes.Add("M400", M400);
            Codes.Add("M420", M420);
            Codes.Add("M900", M900);

            // Add common peripheral codes here. 
            PeripheralMCode.Add(106, M106);
            PeripheralMCode.Add(140, M140);
            PeripheralMCode.Add(141, M141);
            PeripheralMCode.Add(190, M190);
            PeripheralMCode.Add(191, M191);
        }
        public virtual void CreateStatus()
        {
            // Load Configuration 
            // Instiate
            ToolHeadStatusList = new List<IToolStatus>();

            // create a monitor
            _statusMonitor = new AgitoMonitor(_messengers, _statusSettings.StatusRefreshPeriod);
            _statusMonitor.OnCycleEnded -= StatusMonitor_OnCycleEnded;
            _statusMonitor.OnCycleEnded += StatusMonitor_OnCycleEnded;

            _alarmsMonitor = new AgitoMonitor(_messengers, _eventSettingsCommon.EventRefreshPeriod);
            _alarmsMonitor.OnCycleEnded -= CheckAlarms;
            _alarmsMonitor.OnCycleEnded += CheckAlarms;

            var controllerWareVersions = new Dictionary<ControllerWareVersions, Version>
            {
                {ControllerWareVersions.Firmware, MinFirmwareVersion },
                {ControllerWareVersions.UserProgram, MinUserProgramVersion }
            };

            // Controller Alarms
            for (int i = 0; i < Controllers.Count; i++)
            {
                var controllerAlarm = new AgitoControllerAlarms(Common.Events.ModelNameConversions.Controller(i), Controllers[i], controllerWareVersions);

                ControllerAlarmList.Add(controllerAlarm);

                _alarmsMonitor.agitoStatusItems.AddRange(controllerAlarm.CreateStatusList());
            }

            _statusMonitor.UpdateBulkMessage();
            _alarmsMonitor.UpdateBulkMessage();

            BuildErrorSnapshot();
        }
        /// <summary>
        /// Create the peripheral status, intended to be called inside CreateStatus before updating the monitors
        /// </summary>
        protected abstract void CreatePeripheralStatus();
        #endregion

        #region IHse

        protected sealed override List<IToolhead> BasicToolHeads => ToolHeads.ToList<IToolhead>();

        public List<IHsehead> ToolHeads { get; protected set; }
        public IHsehead CurrentToolHead => ToolHeads[ActiveToolHeadId];
        /// <summary>
        /// Contains all parameters related to bed control
        /// </summary>
        public IBedSettings BedSettings { get; set; }
        public List<IToolAlarm> ToolHeadAlarmsList { get; } = new List<IToolAlarm>();

        /// <summary>
        /// Returns involved toolheads on a gcode file
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public List<int> GetInvolvedToolheadsOnGcode(string gcode)
        {
            var involvedToolheads = new List<int>();

            int currentToolhead = 0;

            if (!File.Exists(gcode))
                return involvedToolheads;

            using (FileStream fs = File.Open(gcode, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (BufferedStream bs = new BufferedStream(fs))
            using (StreamReader sr = new StreamReader(bs))
            {
                string s;
                while ((s = sr.ReadLine()) != null)
                {
                    s = s.Trim();
                    if (s.StartsWith(";"))
                        continue;

                    //TODO: Parse to support N number of toolheads

                    if (s.Contains(';'))
                    {
                        s = s.Split(";")[0];
                    }

                    if (s.StartsWith("T0"))
                    {
                        currentToolhead = 0;
                    }

                    if (s.StartsWith("T1"))
                    {
                        currentToolhead = 1;
                    }

                    if (s.StartsWith("G") && s.Contains('E') && !involvedToolheads.Contains(currentToolhead))
                    {
                        if (!involvedToolheads.Contains(currentToolhead))
                        {
                            involvedToolheads.Add(currentToolhead);
                        }
                    }


                }
            }
            return involvedToolheads;

        }
        public abstract bool UnloadToolhead(int toolheadId, double tempRef, double speed, double length, CancellationToken canToken);
        public abstract bool LoadToolhead(int toolheadId, double tempRef, double speed, double length);
        public abstract bool EnableHeaterAndWaitTemperature(int toolheadId, double tempRef);
        public abstract bool EnableHeaterWithoutWaitToReachTemperature(int toolheadId, double tempRef);

        /// <summary>
        /// UserParameters
        /// </summary>
        //TODO: Move Park Code to here if is generic
        public abstract void Park(ParkOptions parkOptions = ParkOptions.Purge, bool retractExtruder = false);

        /// <summary>
        /// ToolHeadStatusList
        /// </summary>
        public List<IToolStatus> ToolHeadStatusList { get; protected set; } = new List<IToolStatus>();

        #endregion

        #region Cnc
        protected override double GetFeedRate()
        {
            if (IsCnCRunning)
            {
                return Controller101.CNCA.CNC_FIFO_Involved_Axes == CNCMemberAxes.C ? 0 : X0.ConvertToUserUnits(Controller101.CNCA.DPosRef);
            }

            return CurrentToolHead.Speed;
        }
        public override void PushPrintState()
        {
            //Clear queue so we're the only print state saved
            _axesPrintPositions.Clear();

            // Save toolhead position
            foreach (HseToolheadBase t in ToolHeads)
            {
                _axesPrintPositions.Enqueue(t.X.Position);
                _axesPrintPositions.Enqueue(t.Y.Position);
                _axesPrintPositions.Enqueue(t.Heater.Setpoint);
                t.Extruder.PushRegisters();
                Logger.WriteInfo($"Saved {t.ID}: X{t.X.Position} Y{t.Y.Position} Z{Z0.Position} H{t.Heater.Setpoint}");
            }

            // Save bed position
            _axesPrintPositions.Enqueue(Z0.Position);
        }
        #endregion

        #region IMachine.Properties



        #endregion

        #region IMachine.Methods

        /// <summary>
        /// Reset all axes
        /// </summary>
        public override void ResetAxes()
        {
            MainAxes.ForEach(a => a.Reset());
            Extruders.ForEach(a => a.Reset());
            List<bool> heaterEnables = Heaters.Select(h => h.IsEnabled).ToList();
            Heaters.ForEach(a => a.Reset());
            foreach ((AgitoHeater agitoHeater, bool b) in Heaters.Zip(heaterEnables, (heater, b) => (heater, b)))
            {
                if (!b)
                {
                    agitoHeater.Enable = false;
                }
            }
        }

        public override void AbortAll()
        {
            MainAxes.ForEach(a => a.Abort());
            MainAxes.ForEach(a => a.Disable());
            Extruders.ForEach(e => e.Abort());
            Extruders.ForEach(e => e.Disable());
            Heaters.ForEach(h => h.Disable());
        }

        public override void StopAll()
        {
            base.StopAll();
            Extruders.ForEach(e => e.Stop());
        }
        /// <summary>
        /// Assuming Z is the vertical axis this allows to change the limits depending if is printing or on standby operation
        /// Printing allows to go closer while standby protects the tool from user 
        /// Calibrations routines should handle limits to allow probing
        /// </summary>
        /// <param name="inCnc"></param>
        public override void SetZLimits(bool inCnc = false)
        {
            double zBedMinPosition = 0;


            if (inCnc)
            {
                zBedMinPosition = BedSettings.MinPositionOnPrint;
            }
            else
            {
                zBedMinPosition = BedSettings.MinPositionOnNonPrint;
            }

            //Z0.Disable();
            Z0.SetPositionLimits(zBedMinPosition, ToolHeads[0].Z.HomePosition);
            //Z0.Enable();
        }

        #endregion

        #region AgitoProduct
        public virtual void BuildErrorSnapshot()
        {


            // Add Messenger Items
            var messengerList = new List<IStatusItem<int>>();
            foreach (var msg in _messengers)
            {
                messengerList.Add(new AgitoStatusItem<int>(msg, "AProgStatAll", x => x) { Name = "IsUserProgramsOk"}) ;
            }

            _agitoSnapshotItems.AddRange(messengerList);

            // Add CNCStatus
            var cncStatusList = new List<IStatusItem<int>>()
            {
                new AgitoStatusItem<int>(Messenger101, "CNCAStatus[9]", x=> x){ Name = "SegmentId"}
            };

            // Add Singlehead Items

            AgitoDigitalInput hozzleSafety_T0 = ToolHeads[0].HozzleSafetyStatus as AgitoDigitalInput;
            var singleHeadList = new List<IStatusItem<int>>()
            {
               new AgitoStatusItem<int>(ToolHeads[0].X as Axis, "ConFlt", x => x)           {Name = "X_ConFlt" },
               new AgitoStatusItem<int>(ToolHeads[0].Y as Axis, "ConFlt", x => x)           {Name = "Y_ConFlt" },
               new AgitoStatusItem<int>(ToolHeads[0].Z as Axis, "ConFlt", x => x)           {Name = "Z_ConFlt" },
               new AgitoStatusItem<int>(ToolHeads[0].Extruder as Axis, "ConFlt", x => x)    {Name = "E_ConFlt" },
               new AgitoStatusItem<int>(ToolHeads[0].Heater as Axis, "ConFlt", x => x)      {Name = "H0_ConFlt" },


               new AgitoStatusItem<int>(ToolHeads[0].X as Axis, "PosRef", x => x)           {Name = "X_PosRef" },
               new AgitoStatusItem<int>(ToolHeads[0].Y as Axis, "PosRef", x => x)           {Name = "Y_PosRef" },
               new AgitoStatusItem<int>(ToolHeads[0].Z as Axis, "PosRef", x => x)           {Name = "Z_PosRef" },
               new AgitoStatusItem<int>(ToolHeads[0].Extruder as Axis, "PosRef", x => x)    {Name = "E_PosRef" },

               new AgitoStatusItem<int>(ToolHeads[0].X as Axis, "Pos", x => x)           {Name = "X_Pos" },
               new AgitoStatusItem<int>(ToolHeads[0].Y as Axis, "Pos", x => x)           {Name = "Y_Pos" },
               new AgitoStatusItem<int>(ToolHeads[0].Z as Axis, "Pos", x => x)           {Name = "Z_Pos" },
               new AgitoStatusItem<int>(ToolHeads[0].Extruder as Axis, "Pos", x => x)    {Name = "E_Pos" },


                new AgitoStatusItem<int>(ToolHeads[0].X as Axis, "HWProtectBits", x => x)           {Name = "X_HWProtectBits" },
                new AgitoStatusItem<int>(ToolHeads[0].Y as Axis, "HWProtectBits", x => x)           {Name = "Y_HWProtectBits" },
                new AgitoStatusItem<int>(ToolHeads[0].Z as Axis, "HWProtectBits", x => x)           {Name = "Z_HWProtectBits" },
                new AgitoStatusItem<int>(ToolHeads[0].Extruder as Axis, "HWProtectBits", x => x)    {Name = "E_HWProtectBits" },
                new AgitoStatusItem<int>(ToolHeads[0].Heater as Axis, "HWProtectBits", x => x)      {Name = "H0_HWProtectBits" },


                new AgitoStatusItem<int>(hozzleSafety_T0.IOSource, "DInPort", x => (x & (1 << hozzleSafety_T0.InputNum - 1)) != 0 ? 1 : 0)
                {
                    Name = "H0_SafetyRelay"
                },

                new AgitoStatusItem<int>(ToolHeads[0].X as Axis, "StatReg", x => x)         {Name = "X_StatReg" },
                new AgitoStatusItem<int>(ToolHeads[0].Y as Axis, "StatReg", x => x)         {Name = "Y_StatReg" },
                new AgitoStatusItem<int>(ToolHeads[0].Z as Axis, "StatReg", x => x)         {Name = "Z_StatReg" },
                new AgitoStatusItem<int>(ToolHeads[0].Extruder as Axis, "StatReg", x => x)  {Name = "E_StatReg" },
                new AgitoStatusItem<int>(ToolHeads[0].Heater as Axis, "StatReg", x => x)    {Name = "H0_StatReg" },

                new AgitoStatusItem<int>(ToolHeads[0].X as Axis, "CIStatus[1]", x => x)         {Name = "X_CIStatus[1]" },
                new AgitoStatusItem<int>(ToolHeads[0].Y as Axis, "CIStatus[1]", x => x)         {Name = "Y_CIStatus[1]" },
                new AgitoStatusItem<int>(ToolHeads[0].Z as Axis, "CIStatus[1]", x => x)         {Name = "Z_CIStatus[1]" },
                new AgitoStatusItem<int>(ToolHeads[0].Extruder as Axis, "CIStatus[1]", x => x)  {Name = "E_CIStatus[1]" },
                new AgitoStatusItem<int>(ToolHeads[0].Heater as Axis, "CIStatus[1]", x => x)    {Name = "H0_CIStatus[1]" },

                new AgitoStatusItem<int>(ToolHeads[0].X as Axis, "MotionReason", x => x)        {Name = "X_MotionReason" },
                new AgitoStatusItem<int>(ToolHeads[0].Y as Axis, "MotionReason", x => x)        {Name = "Y_MotionReason" },
                new AgitoStatusItem<int>(ToolHeads[0].Z as Axis, "MotionReason", x => x)        {Name = "Z_MotionReason" },
                new AgitoStatusItem<int>(ToolHeads[0].Extruder as Axis, "MotionReason", x => x) {Name = "E_MotionReason" },

                new AgitoStatusItem<int>(Messenger101, (T0.Heater as AgitoHeater).Reg_Temperature.ToString(), x => x ){ Name = "H0_Temperature"},
                new AgitoStatusItem<int>(Messenger101, (T0.Heater as AgitoHeater).Reg_TemperatureReference.ToString(), x => x ){ Name = "H0_Setpoint"},
                new AgitoStatusItem<int>(T0.Heater as AgitoHeater, "MotorOn", x => x){ Name = "H0_Enabled"},

            };

            _agitoSnapshotItems.AddRange(singleHeadList);

            // Split items in corresponding messenger
            foreach (Messenger msgr in _messengers)
            {
                _messengersSnapshotList.Add(_agitoSnapshotItems.Where(items => ((IAgitoStatusItem)items).Messenger == msgr).ToList());
            }

            // Create BulkMessage
            foreach (var itemList in _messengersSnapshotList)
            {
                StringBuilder sb = new StringBuilder();
                itemList.ForEach(item => sb.Append(((IAgitoStatusItem)item).Message + ";"));
                _snapshotBulkMessage.Add(sb.ToString());
            }
        }

        #endregion

        #region IDescribe

        public string Describe(string Preface = "")
        {
            return GetType().ToString();
        }

        #endregion IDescribe

        #region TouchRoutines
        // Touch routines should be out of interface since only needed on Controller testing but not for HMI

        /// <summary>
        /// Returns true if error is found on routine result
        /// </summary>
        /// <param name="result"></param>
        /// <param name="location"></param>
        protected bool CheckTouchSensorError(TouchRoutineResult result, string TouchStep)
        {
            switch (result)
            {
                case TouchRoutineResult.Successful:
                    Logger.WriteInfo($"Sample: {GetTouchSample()}");
                    return false;
                default:
                    AbortAll();
                    var message = $"{TouchStep}: Touch Routine T{ActiveToolHeadId} {result.ToString()}";
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.TOUCHSENSOR_ERROR, ModelNames.Calibrations, message));
                    Z0.MinPositionLimit = Z0.InitialConfiguration.MinPositionLimit;
                    return true;
            }
        }
        public virtual double GetTouchSample(int toolHead = -1)
        {
            var currentToolhead = (toolHead < 0 ? CurrentToolHead : ToolHeads[toolHead]) as HseToolheadBase;
            return Z0.ConvertToUserUnits(Controller101.GetRegister<int>(currentToolhead.Reg_TouchSample.ToString())) + currentToolhead.TriggerDistance;
        }
        public virtual double GetTouchSampleWithoutTriggerDist(int toolHead = -1)
        {
            var currentToolhead = (toolHead < 0 ? CurrentToolHead : ToolHeads[toolHead]) as HseToolheadBase;
            return Z0.ConvertToUserUnits(Controller101.GetRegister<int>(currentToolhead.Reg_TouchSample.ToString()));
        }

        #endregion TouchRoutines

        #region Properties

        public IBedMapSettings BedMapSettings { get; set; }
        public IBedMapResultSettings BedMapResults { get; set; }

        #endregion Properties

        #region Protected

        /// <summary>
        /// Main T0 Gantry Axes
        /// </summary>
        protected AgitoMainAxis X0 { get; set; }

        /// <summary>
        /// Main T0 Gantry Axes
        /// </summary>
        protected AgitoMainAxis Y0 { get; set; }

        /// <summary>
        /// Main T0 Gantry Axes
        /// </summary>
        protected AgitoMainAxis Z0 { get; set; }

        /// <summary>
        /// T0 Extruder
        /// </summary>
        protected AgitoExtruder E0 { get; set; }

        /// <summary>
        /// T0 Heater
        /// </summary>
        protected AgitoHeater H0 { get; set; }

        /// <summary>
        /// T0 Heater
        /// </summary>
        protected HseToolheadBase T0 { get; set; }

        /// <summary>
        /// Heaters
        /// </summary>
        protected List<AgitoHeater> Heaters { get; set; }

        /// <summary>
        /// Extruders
        /// </summary>
        protected List<AgitoExtruder> Extruders { get; set; }

        protected virtual void StatusMonitor_OnCycleEnded()
        {

        }
        protected bool IsHeaterAtTemp(double percentThreshold = 5, int toolhead = -1, bool waitCheckCooldown = false)
        {
            // default to active toolhead
            toolhead = toolhead == -1 ? (int)CurrentToolHead.ID : toolhead;
            double standbyTemp = UserSettings.ToolheadStandbyTemps[toolhead];

            double temp = (ToolHeads[toolhead] as HseToolheadBase).Heater.Temperature;
            double setpoint = (ToolHeads[toolhead] as HseToolheadBase).Heater.Setpoint;

            if (waitCheckCooldown)
            {
                // special case for setpoints that are below temperatures that can be cooled easily
                if (setpoint < 100)
                {
                    return temp < Math.Max(100, standbyTemp);
                }

                return Math.Abs(setpoint - temp) <= setpoint * (percentThreshold / 100.0);
            }
            else
            {
                return temp > setpoint * (100 - percentThreshold) / 100;
            }
        }
        /// <summary>
        /// Set all axes back to default axis limits
        /// restricted XY travel to prevent crossover and machine parameter Z1 values
        /// </summary>
        protected void SetDefaultLimits()
        {
            // Alexie - Need to make a change to .MinPositionLimit (and max) those properties read/write from the controller
            //          They do not actually return the config values. 

            foreach (var th in ToolHeads)
            {
                if (th.ID == 0)
                {
                    th.X.SetPositionLimits((th.X as AgitoMainAxis).InitialConfiguration.MinPositionLimit, (th.X as AgitoMainAxis).InitialConfiguration.MaxPositionLimit);
                    th.Y.SetPositionLimits((th.Y as AgitoMainAxis).InitialConfiguration.MinPositionLimit, (th.Y as AgitoMainAxis).InitialConfiguration.MaxPositionLimit);
                }
            }
            SetZLimits(false);
        }
        
        /// <summary>
        /// Main function to validate system and create Alarms
        /// </summary>
        protected virtual void CheckAlarms()
        {
            TaskEventBase Task = null;

            // General Axes Errors

            foreach (IControllerAlarm controller in ControllerAlarmList)
            {
                if (controller.ControllerErrorCode == ControllerErrorCodes.USER_PROGRAM_ERROR)
                {
                    DoOneEvent(HseEvents.USER_PROGRAM_ERROR, controller.ModelName, $"{controller.ControllerErrorCode}", ref Task);
                }
                else if ((ReportedEvents & HseEvents.USER_PROGRAM_ERROR) != 0)
                {
                    ReportedEvents &= ~HseEvents.USER_PROGRAM_ERROR;
                    Task = HseEventArgs.Task(this, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.USER_PROGRAM_ERROR,
                                                                                    controller.ModelName, ""), Task);
                }

                if (controller.ControllerErrorCode == ControllerErrorCodes.DISCONNECTION)
                {
                    DoOneEvent(HseEvents.COMMUNICATION, controller.ModelName, $"{controller.ControllerErrorCode}", ref Task);
                }
                else if ((ReportedEvents & HseEvents.COMMUNICATION) != 0)
                {
                    ReportedEvents &= ~HseEvents.COMMUNICATION;
                    Task = HseEventArgs.Task(this, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.COMMUNICATION,
                                                                                    controller.ModelName, ""), Task);
                }

            }

            if (Task != null)
            {
                CommonEvents.Processor.AddTask(Task);
            }
        }


        protected HseEvents ReportedEvents = HseEvents.NO_EVENT;
        protected void DoOneEvent(HseEvents EventToDo, ModelNames Model, string Message, ref TaskEventBase Task)
        {
            if (!DisableEvents.HasFlag(EventToDo))               // Not ignoring this event
            {
                if (!ReportedEvents.HasFlag(EventToDo))          // Haven't reported yet
                {
                    ReportedEvents |= EventToDo;
                    MainState ApplicableCriticalStates = PrinterStates.AllStates;
                    CriticalStates.TryGetValue(EventToDo, out ApplicableCriticalStates);

                    ErrorSeverity Severity = (ApplicableCriticalStates & PrinterState) != 0 ? ErrorSeverity.Critical : ErrorSeverity.NonCritical;

                    Task = HseEventArgs.Task(this, new HseEventArgs(Severity, (uint)EventToDo, Model, Message), Task);
                }
            }
        }
        #endregion Protected

    }
}
