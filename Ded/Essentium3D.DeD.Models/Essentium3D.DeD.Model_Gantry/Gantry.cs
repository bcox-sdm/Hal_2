using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using Essentium3D.Agito.Domain;

namespace Essentium3D.DeD.Model_Gantry
{
    public class Gantry : ModelBase
    {
        private bool GantrySetupDone = false;

        public Gantry(string Name, string ConfigFile) : base(Name)
        {
            CommonEvents.SoftInit.RegisterEventGate(this, SoftInitGateHandler);

            SetupGantry();
        }

        // These const's are temporary, const strings below will be in a setup file
        private const string Port_X = "A";      // bdc temp
        private const string Port_Y = "B";      // bdc temp
        private const string Port_Z = "C";      // bdc temp
        private const string Port_E = "D";      // bdc temp

        private const string Controller101 = "Controller101";
        private const string StatusMon = "Status";

        private void SetupGantry()
        {
            List<MonitorItemBase> list = new List<MonitorItemBase>()
            {
                new MonitorItem<ConFlt>(Controller101, StatusMon, Port_X, "ConFlt", x => (ConFlt)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.ControllerFault, new Int2String2Args(x) { I = (int)AxisID.X, I2 = (int)x })),
                new MonitorItem<ConFlt>(Controller101, StatusMon, Port_Y, "ConFlt", x => (ConFlt)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.ControllerFault, new Int2String2Args(x) { I = (int)AxisID.Y, I2 = (int)x })),
                new MonitorItem<ConFlt>(Controller101, StatusMon, Port_Z, "ConFlt", x => (ConFlt)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.ControllerFault, new Int2String2Args(x) { I = (int)AxisID.Y, I2 = (int)x })),
                new MonitorItem<ConFlt>(Controller101, StatusMon, Port_E, "ConFlt", x => (ConFlt)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.ControllerFault, new Int2String2Args(x) { I = (int)AxisID.Z, I2 = (int)x })),

                new MonitorItem<HWProtectBits>(Controller101, StatusMon, Port_X, "HWProtectBits", x => (HWProtectBits)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.HWProtectBits, new IntIntArgs() { I = (int)AxisID.X, I2 = (int)x })),
                new MonitorItem<HWProtectBits>(Controller101, StatusMon, Port_Y, "HWProtectBits", x => (HWProtectBits)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.HWProtectBits, new IntIntArgs() { I = (int)AxisID.Y, I2 = (int)x })),
                new MonitorItem<HWProtectBits>(Controller101, StatusMon, Port_Z, "HWProtectBits", x => (HWProtectBits)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.HWProtectBits, new IntIntArgs() { I = (int)AxisID.Z, I2 = (int)x })),
                new MonitorItem<HWProtectBits>(Controller101, StatusMon, Port_E, "HWProtectBits", x => (HWProtectBits)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.HWProtectBits, new IntIntArgs() { I = (int)AxisID.E, I2 = (int)x })),

                new MonitorItem<StatReg>(Controller101, StatusMon, Port_X, "StatReg", x => (StatReg)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.StatusRegister, new IntIntArgs() { I = (int)AxisID.X, I2 = (int)x })),
                new MonitorItem<StatReg>(Controller101, StatusMon, Port_Y, "StatReg", x => (StatReg)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.StatusRegister, new IntIntArgs() { I = (int)AxisID.Y, I2 = (int)x })),
                new MonitorItem<StatReg>(Controller101, StatusMon, Port_Z, "StatReg", x => (StatReg)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.StatusRegister, new IntIntArgs() { I = (int)AxisID.Z, I2 = (int)x })),
                new MonitorItem<StatReg>(Controller101, StatusMon, Port_E, "StatReg", x => (StatReg)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.StatusRegister, new IntIntArgs() { I = (int)AxisID.E, I2 = (int)x })),

                new MonitorItem<CiStatus_1>(Controller101, StatusMon, Port_X, "CIStatus[1]", x => (CiStatus_1)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.CiStatus1, new IntIntArgs() { I = (int)AxisID.X, I2 = (int)x })),
                new MonitorItem<CiStatus_1>(Controller101, StatusMon, Port_Y, "CIStatus[1]", x => (CiStatus_1)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.CiStatus1, new IntIntArgs() { I = (int)AxisID.Y, I2 = (int)x })),
                new MonitorItem<CiStatus_1>(Controller101, StatusMon, Port_Z, "CIStatus[1]", x => (CiStatus_1)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.CiStatus1, new IntIntArgs() { I = (int)AxisID.Z, I2 = (int)x })),
                new MonitorItem<CiStatus_1>(Controller101, StatusMon, Port_E, "CIStatus[1]", x => (CiStatus_1)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.CiStatus1, new IntIntArgs() { I = (int)AxisID.E, I2 = (int)x })),

               // new MonitorItem<int>(Controller101, StatusMon, (this.Extruder as AgitoExtruder).JamDetectionCounter.Mnemonic, x => x, x => new TaskEvent<IntArgs>(this, CommonEvents.JammingCounter, new IntArgs() { I = x })),
            };

            TaskEventBase Task = new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(SetupCompleteHandler));
                                                                    // Add routine to tell us when we are done
            foreach (var item in list)
            {
                Task = new TaskEvent<MonitorItemArgs>(this, CommonEvents.MonitorItem, new MonitorItemArgs(item), Task);
            }

            CommonEvents.Processor.AddTask(Task);
        }

        private bool SetupComplete = false;
        private void SetupCompleteHandler(object obj)
        {
            lock (this)
            {
                if (SoftInitGateRequested)
                    CommonEvents.SoftInit.ReleaseEvent(this);
                else
                    SetupComplete = true;
            }
        }

        private bool SoftInitGateRequested = false;
        private void SoftInitGateHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            lock (this)
            {
                if (SetupComplete)
                    CommonEvents.SoftInit.ReleaseEvent(this);
                else
                    SoftInitGateRequested = true;
            }
        }

        protected override void Dispose(bool Disposing)
        {
        }
    }
}
