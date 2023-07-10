using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Hse240.Settings;
using Essentium3D.Storage.Model.MaterialManagment;
using System.Collections.Generic;

namespace Essentium3D.Hse240.Models
{
    public class Hse240ToolheadAlarms : AgitoToolheadAlarms
    {
        public AxisErrorCodes H1_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltH1.Value) | AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegH1.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_H1.Value); //

        // Flags
        internal AgitoStatusItem<ConFlt> ConFltH1 { get; private set; }

        public AgitoStatusItem<HWProtectBits> HWProtectBitsH1 { get; private set; }

        public IStatusItem<StatReg> StatRegH1 { get; private set; }

        public IStatusItem<CiStatus_1> CiStatus_1_H1 { get; private set; }

        public IStatusItem<bool> HozzleSafety1 { get; private set; }

        public IStatusItem<double> VacuumPressure { get; private set; }

        private readonly AgitoToolheadBase _toolHead1;

        public Hse240ToolheadAlarms(List<AgitoToolheadBase> toolheads, bool enableZMonitor = true) : base(toolheads[0], enableZMonitor)
        {
            _toolHead1 = toolheads[1];

            InitializeItems();
        }
        private void InitializeItems()
        {
            AgitoDigitalInput hozzleSafety = _toolHead1.HozzleSafetyStatus as AgitoDigitalInput;

            HozzleSafety1 = new AgitoStatusItem<bool>(hozzleSafety.Axis, "DInPort", x => (x & 1 << hozzleSafety.InputNum - 1) != 0, x => new TaskEvent(_toolHead1, AppEvents.ToolHeadRelayOn, new IntBoolArgs() { I = 1, B = x }));

            ConFltH1 = new AgitoStatusItem<ConFlt>(_toolHead1.Heater as Axis, "ConFlt", x => (ConFlt)x, x => new TaskEvent(_toolHead1, AppEvents.ControllerFault, new Int2String2Args(x) { I = (int)AxisID.H1, I2 = (int)x }));

            HWProtectBitsH1 = new AgitoStatusItem<HWProtectBits>(_toolHead1.Heater as Axis, "HWProtectBits", x => (HWProtectBits)x, x => new TaskEvent(_toolHead1, AppEvents.HWProtectBits, new IntIntArgs() { I = (int)AxisID.H1, I2 = (int)x }));

            StatRegH1 = new AgitoStatusItem<StatReg>(_toolHead1.Heater as AgitoHeater, "StatReg", x => (StatReg)x, x => new TaskEvent(_toolHead1, AppEvents.StatusRegister, new IntIntArgs() { I = (int)AxisID.H1, I2 = (int)x }));

            CiStatus_1_H1 = new AgitoStatusItem<CiStatus_1>(_toolHead1.Heater as AgitoHeater, "CIStatus[1]", x => (CiStatus_1)x, x => new TaskEvent(_toolHead1, AppEvents.CiStatus1, new IntIntArgs() { I = (int)AxisID.H1, I2 = (int)x }));

            VacuumPressure = new AgitoStatusItem<double>((_toolHead1.X as AgitoMainAxis).Messenger, "AAInPort[1]", x => x, x => new TaskEvent(_toolHead1, AppEvents.VacuumPressure, new DoubleArgs() { D = x }));       
        }

        public new List<IStatusItem> CreateStatusList()
        {
            List<IStatusItem> statusItems = base.CreateStatusList();

            statusItems.Add(HozzleSafety1);
            statusItems.Add(ConFltH1);
            statusItems.Add(HWProtectBitsH1);
            statusItems.Add(StatRegH1);
            statusItems.Add(CiStatus_1_H1);
            statusItems.Add(VacuumPressure);

            return statusItems;
        }

        private new List<AxisErrorCodes> GetAxisList()
        {
            List<AxisErrorCodes> axisList = base.GetAxisList();
            axisList.Add(H1_Errors);
            return axisList;
        }

        public new string ReportVendorError()
        {
            string errorReport = base.ReportVendorError();

            errorReport += $"\nToolHead {_toolHead1.ID} Error Report:\n";

            if (H1_Errors != AxisErrorCodes.NO_ERROR)
            {
                errorReport += "Heater: ";
                if (ConFltH1.Value != ConFlt.NO_FAULT)
                    errorReport += AgitoErrorMapper.GetAgitoErrorDescription((int)ConFltH1.Value) + "\n";
                AxisErrorCodes error = AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegH1.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_H1.Value);
                if (error != AxisErrorCodes.NO_ERROR)
                    errorReport += $"{error} \n";
            }
            else
            {
                errorReport += "No Error";
            }

            return errorReport;
        }
    }
}
