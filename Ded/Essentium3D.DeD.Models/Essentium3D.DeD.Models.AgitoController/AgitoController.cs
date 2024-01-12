using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.DeD.Models;

namespace Essentium3D.DeD.Models.AgitoController
{
    public class AgitoController : ModelBase
    {
        private AgitoControllerSettings Settings;

        #region ControllerProperties
        public bool IsCnCRunning => Controller101.CNCA.CNC_FIFO_MotionStatus == CNCFIFOMotionStatus.IN_MOTION;

        #endregion ControllerProperties

        public AgitoController(string Name, string ConfigFile) : base(Name)
        {
            Settings = AgitoControllerSettings.Load(ConfigFile);

            GatedEventBase.Subscribe(AppEvents.StartCNC, StartCNCHandler);
            GatedEventBase.Subscribe(AppEvents.SelectFileResponse, SelectFileResponseHandler);
            GatedEventBase.Subscribe(AppEvents.ArgonValveOpen, ArgonValveOpenHandler);
            GatedEventBase.Subscribe(CommonEvents.Abort, AbortHandler);
            GatedEventBase.Subscribe(CommonEvents.IsAborted, IsAbortedHandler);

            AppEvents.WaitForCNC.RegisterEventGate(this, WaitForCNCGateHandler);
        }

        private string SelectedFile;
        public void SelectFileResponseHandler(IDescribe Sender, GatedEventBase ThisEvent, Int2String2Args Args)
        {
            if (Args.S != "")
            {
                SelectedFile = Args.S;
            }
        }

        public void WaitForCNCGateHandler(IDescribe Sender, GatedEventBase ThisEvent, WaitForEventArgs Args)
        {
            if (!IsCNCRunning)
                ThisEvent.ReleaseEvent(this);
        }
        public void StartCNCHandler(IDescribe Sender, GatedEventBase ThisEvent, StringArgs Args)
        {
            IsPaused = false;
            // File Conversion
            Logger.WriteDebug("Converting Gcode...");
            string fileToProcess = Args.S;
            _gcodeSegmentStreamer = new GcodeSegmentStreamer(fileToProcess, _toolHeads, CncSettings, BedSettings, LaserSettings, Codes);


            // Buffer Preparation
            Controller101.CNCA.Clear();
            Controller101.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            Logger.WriteDebug($"Initial Buffer size: {CNCFreeSpace}, number of GCodeLines = {_gcodeSegmentStreamer.TotalGcodeLines}");
            _gcodeTotal = _gcodeSegmentStreamer.TotalGcodeLines;

            Logger.WriteDebug($"Downloading Segments...");
            FillBuffer(CncSettings.ComputerBufferSize);
            Logger.WriteDebug($"After Preload Buffer size: {CNCFreeSpace}, number of Remaining Lines = {_gcodeSegmentStreamer.TotalGcodeLines - _gcodeSegmentStreamer.LastProcessedGcodeLine}");

            Controller101.CNCA.Start();
        }

        public override void RestartCNC()
        {
            PopPrintState();
            PauseCNC();

            IsPaused = false;

            // Buffer Preparation (without clear)
            Controller101.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            _toolHeads.ForEach(t => t.Extruder.Enable());
            Controller101.CNCA.Start();

            foreach (AgitoToolheadBase t in _toolHeads)
            {
                t.Extruder.PopRegisters(usePTP: false);
            }

            Thread.Sleep(200);

            ResumeCNC();
        }

        public void PopPrintState()
        {
            // Do XY motions first
            foreach (AgitoToolheadBase t in _toolHeads)
            {
                double xPos = _axesPrintPositions.Dequeue();
                double yPos = _axesPrintPositions.Dequeue();
                double hSet = _axesPrintPositions.Dequeue();

                // Heat up
                t.Heater.SetTemp(hSet);

                // Move
                t.X.MoveAbsolute(xPos, XYSpeed);
                t.Y.MoveAbsolute(yPos, XYSpeed);
            }

            // Wait for everything
            foreach (AgitoToolheadBase t in _toolHeads)
            {
                SpinWait.SpinUntil(() => !t.IsInMotion, 60 * 1000);
                SpinWait.SpinUntil(() => IsHeaterAtTemp(5, t.GetId()), 60 * 1000);
            }

            // Do Z motion last
            Z0.MoveAbsolute(_axesPrintPositions.Dequeue(), ZSpeed);
            SpinWait.SpinUntil(() => !Z0.IsInMotion, 60 * 1000);
        }

        public override void StopCNC()
        {
            IsPaused = false;
            Logger.WriteDebug("Stopping CNC...");
            _gcodeSegmentStreamer.Close();

            Controller101.CNCA.StopCNC();
        }

        private bool ArgonValveOpen = false;
        private void ArgonValveOpenHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            ArgonValveOpen = Args.B;
        }

        private void AbortHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            AbortAll();
            Logger.WriteInfo("Aborted");
            CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, CommonEvents.IsAborted, new BoolArgs() { B = true }));
        }

        private bool IsAborted = false;
        private void IsAbortedHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            IsAborted = Args.B;
        }

        protected override void Dispose(bool IsDisposing)
        { }
    }
}
