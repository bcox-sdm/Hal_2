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

        public Gantry()
        {
            CommonEvents.SoftInit.RegisterEventGate(this, SoftInitGateHandler);

            SetupGantry();
        }

        // These const's are temporary, const strings below will be in a setup file
        private const string Port_X = "A";      // bdc temp
        private const string Port_Y = "B";      // bdc temp
        private const string Port_Z = "C";      // bdc temp
        private const string Port_E = "D";      // bdc temp

        private void SetupGantry()
        {
            //var Task = new TaskEvent(this, CommonEvents.MonitorItem, new MonitorItemArgs(new MonitorItem<ConFlt>("Controller101", "Fast", AxisID.X.ToString(), "ConFlt", x => (ConFlt)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.ControllerFault, new Int2String2Args(x) { I = (int)AxisID.X, I2 = (int)x }))));

            List<MonitorItemBase> list = new List<MonitorItemBase>()
            {
                new MonitorItem<ConFlt>(Names.C101, Names.Status, "ConFlt", Port_X, x => (ConFlt)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.ControllerFault, new Int2String2Args(x) { I = (int)AxisID.X, I2 = (int)x })),
                new MonitorItem<ConFlt>(Names.C101, Names.Status, "ConFlt", Port_Y, x => (ConFlt)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.ControllerFault, new Int2String2Args(x) { I = (int)AxisID.Y, I2 = (int)x })),
                new MonitorItem<ConFlt>(Names.C101, Names.Status, "ConFlt", Port_Z, x => (ConFlt)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.ControllerFault, new Int2String2Args(x) { I = (int)AxisID.Y, I2 = (int)x })),
                new MonitorItem<ConFlt>(Names.C101, Names.Status, "ConFlt", Port_E, x => (ConFlt)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.ControllerFault, new Int2String2Args(x) { I = (int)AxisID.Z, I2 = (int)x })),

                new MonitorItem<ConFlt>(Names.C101, Names.Status, "ConFlt", x => (ConFlt)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.ControllerFault, new Int2String2Args(x) { I = (int)AxisID.E, I2 = (int)x })),

                new MonitorItem<HWProtectBits>(Names.C101, Names.Status, "HWProtectBits", Port_X, x => (HWProtectBits)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.HWProtectBits, new IntIntArgs() { I = (int)AxisID.X, I2 = (int)x })),
                new MonitorItem<HWProtectBits>(Names.C101, Names.Status, "HWProtectBits", Port_Y, x => (HWProtectBits)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.HWProtectBits, new IntIntArgs() { I = (int)AxisID.Y, I2 = (int)x })),
                new MonitorItem<HWProtectBits>(Names.C101, Names.Status, "HWProtectBits", Port_Z, x => (HWProtectBits)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.HWProtectBits, new IntIntArgs() { I = (int)AxisID.Z, I2 = (int)x })),
                new MonitorItem<HWProtectBits>(Names.C101, Names.Status, "HWProtectBits", Port_E, x => (HWProtectBits)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.HWProtectBits, new IntIntArgs() { I = (int)AxisID.E, I2 = (int)x })),

                new MonitorItem<StatReg>(Names.C101, Names.Status, "StatReg", Port_X, x => (StatReg)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.StatusRegister, new IntIntArgs() { I = (int)AxisID.X, I2 = (int)x })),
                new MonitorItem<StatReg>(Names.C101, Names.Status, "StatReg", Port_Y, x => (StatReg)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.StatusRegister, new IntIntArgs() { I = (int)AxisID.Y, I2 = (int)x })),
                new MonitorItem<StatReg>(Names.C101, Names.Status, "StatReg", Port_Z, x => (StatReg)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.StatusRegister, new IntIntArgs() { I = (int)AxisID.Z, I2 = (int)x })),
                new MonitorItem<StatReg>(Names.C101, Names.Status, "StatReg", Port_E, x => (StatReg)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.StatusRegister, new IntIntArgs() { I = (int)AxisID.E, I2 = (int)x })),

                new MonitorItem<CiStatus_1>(Names.C101, Names.Status, "CIStatus[1]", Port_X, x => (CiStatus_1)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.CiStatus1, new IntIntArgs() { I = (int)AxisID.X, I2 = (int)x })),
                new MonitorItem<CiStatus_1>(Names.C101, Names.Status, "CIStatus[1]", Port_Y, x => (CiStatus_1)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.CiStatus1, new IntIntArgs() { I = (int)AxisID.Y, I2 = (int)x })),
                new MonitorItem<CiStatus_1>(Names.C101, Names.Status, "CIStatus[1]", Port_Z, x => (CiStatus_1)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.CiStatus1, new IntIntArgs() { I = (int)AxisID.Z, I2 = (int)x })),
                new MonitorItem<CiStatus_1>(Names.C101, Names.Status, "CIStatus[1]", Port_E, x => (CiStatus_1)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.CiStatus1, new IntIntArgs() { I = (int)AxisID.E, I2 = (int)x })),

               // new MonitorItem<int>(Names.C101, Names.Status, (this.Extruder as AgitoExtruder).JamDetectionCounter.Mnemonic, x => x, x => new TaskEvent<IntArgs>(this, CommonEvents.JammingCounter, new IntArgs() { I = x })),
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
