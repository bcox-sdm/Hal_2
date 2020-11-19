using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Configuration;
using Essentium3D.HAL.Builder.Factory;
using System.Collections.Generic;
using Essentium3D.HAL.Builder.Configuration.Vendor.Agito.HSE.Common.Registers;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Essentium3D.Agito.Core;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public partial class DualHeadHSE : SingleHeadHSE
    {
        private string dualheadNamespace = $"{XMLFileNames.HSE}.{XMLFileNames.DUAL_HEAD}";
        private string configFilePath = $"{HSEFilePaths.ESSENTIUM_FOLDER}{HSEFilePaths.CONFIG_FOLDER}";
        private string axisFilePath = $"{HSEFilePaths.ESSENTIUM_FOLDER}{HSEFilePaths.CONFIG_FOLDER}{HSEFilePaths.AGITO_FOLDER}{HSEFilePaths.AXES_FOLDER}";


        public MainAxis X1, Y1; // gantry and head 
        public Extruder E1;
        public Heater H1;

        public override void CreateAxes()
        {
            base.CreateAxes();
            X1 = MainAxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames.X1}", Messenger0); 
            Y1 = MainAxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames.Y1}", Messenger0); 
            E1 = ExtruderFactory.Instance.Create($"{axisFilePath}{HSEFileNames.E1}", Messenger0);
            H1 = HeaterFactory.Instance.Create($"{axisFilePath}{HSEFileNames.H1}", Messenger2, Messenger0);  
        }

        public override void CreateAxesList()
        {
            base.CreateAxesList();
            Controller0Axes.AddRange(new List<Axis> { X1, Y1, E1});
            Controller2Axes.AddRange(new List<Axis> { H1 });
            MainAxes.AddRange(new List<MainAxis> { X1, Y1 });
            Heaters.Add(H1);
            Extruders.Add(E1);
        }


        public override void CreateCncAxes()
        {
            base.CreateCncAxes();

            E1.CncTarget = new Register(Controller0_Registers.EXTRUDER_TARGET_E1);
            E1.CncKValue = new Register(Controller0_Registers.EXTRUDER_KVALUE_E1);
            E1.CncMotionMode = new Register(Controller0_Registers.EXTRUDER_MOTION_MODE_E1);
            E1.CncRatio = new Register(Controller0_Registers.EXTRUDER_RATIO_E1);
            E1.CncSpeed = new Register(Controller0_Registers.EXTRUDER_SPEED_E1);
            E1.CncSynchronizationEnabled = new Register(Controller0_Registers.EXTRUDER_SYNCHRONIZATION_ENABLED_E1);
            E1.SetRegisters();

            H1.Reg_AboveTemperature = new Register(Controller0_Registers.ABOVE_TEMPERATURE_H1);
            H1.Reg_MaxLimit = new Register(Controller0_Registers.TEMPERATURE_MAX_LIMIT_H1);
            H1.Reg_MinLimit = new Register(Controller0_Registers.TEMPERATURE_MIN_LIMIT_H1);
            H1.Reg_Temperature = new Register(Controller0_Registers.TEMPERATURE_H1);
            H1.Reg_TemperatureReference = new Register(Controller0_Registers.TEMPERATURE_REFERENCE_H1);
            H1.Reg_Kp = new Register(Controller2_Registers.KP_H1);
            H1.Reg_Ki = new Register(Controller2_Registers.KI_H1);
            H1.Reg_Kd = new Register(Controller2_Registers.KD_H1);
            H1.Reg_FFW = new Register(Controller2_Registers.FEED_FORWARD_COMPENSATION_H1);
            H1.SetRegisters();

            //Add to Involved Axes using CNCA
            Controller0.CNCA.InvolvedAxes.AddRange(new List<Axis> { X1, Y1 });
        }

        public override void CreatePeripherals()
        {
            base.CreatePeripherals();
        }

        /// <summary>
        /// Create Toolhead using Axis and CNCAxes
        /// </summary>
        public override void CreateToolHead()
        {
            base.CreateToolHead();
            ToolHeads.Add(ToolheadFactory.Instance.Create(new List<MainAxis> { X1, Y1, Z1 }, E1, H1, $"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.TOOLHEAD_1}"));
            ToolHeads[1].PartFan = new SlowPWM(Messenger0,
                                new Register(Controller0_Registers.PART_FAN_T1_ENABLE),
                                new Register(Controller0_Registers.PART_FAN_T1_DUTY));
            ToolHeads[1].Reg_StartTouchRoutine = new Register(Controller0_Registers.START_TOUCH_ROUTINE_T1);
            ToolHeads[1].Reg_TouchDone = new Register(Controller0_Registers.TOUCH_DONE_T1);
            ToolHeads[1].Reg_TouchSample = new Register(Controller0_Registers.SAMPLE_T1);
            ToolHeads[1].TriggerDistance = MachineParameters.TriggerDistance_T1;
        }

    }
}
