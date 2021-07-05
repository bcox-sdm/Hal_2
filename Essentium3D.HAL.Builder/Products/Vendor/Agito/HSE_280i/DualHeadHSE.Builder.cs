using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Configuration;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Factory;
using System.Collections.Generic;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Essentium3D.Agito.Core;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    public partial class DualHeadHSE : SingleHeadHSE
    {
        private string configFilePath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}";
        private string axisFilePath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}{HSEFilePaths.AGITO_FOLDER}{HSEFilePaths.AXES_FOLDER}";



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
            MainAxes.AddRange(new List<AgitoMainAxis> { X1, Y1 });
            Heaters.Add(H1);
            Extruders.Add(E1);
        }


        public override void CreateCncAxes()
        {
            base.CreateCncAxes();

            E1.CncTarget = new Register(Controller101_Registers.EXTRUDER_TARGET_E1);
            E1.CncKValue = new Register(Controller101_Registers.EXTRUDER_KVALUE_E1);
            E1.CncMotionMode = new Register(Controller101_Registers.EXTRUDER_MOTION_MODE_E1);
            E1.CncRatio = new Register(Controller101_Registers.EXTRUDER_RATIO_E1);
            E1.CncSpeed = new Register(Controller101_Registers.EXTRUDER_SPEED_E1);
            E1.CncSynchronizationEnabled = new Register(Controller101_Registers.EXTRUDER_SYNCHRONIZATION_ENABLED_E1);
            E1.JamDetectionCounter = new Register(Controller101_Registers.JAM_DETECTION_COUNTER_E1);
            E1.SetRegisters();

            H1.Reg_AboveTemperature = new Register(Controller101_Registers.ABOVE_TEMPERATURE_H1);
            H1.Reg_MaxLimit = new Register(Controller101_Registers.TEMPERATURE_MAX_LIMIT_H1);
            H1.Reg_MinLimit = new Register(Controller101_Registers.TEMPERATURE_MIN_LIMIT_H1);
            H1.Reg_Temperature = new Register(Controller101_Registers.TEMPERATURE_H1);
            H1.Reg_TemperatureReference = new Register(Controller101_Registers.TEMPERATURE_REFERENCE_H1);
            H1.Reg_Kp = new Register(Controller102_Registers.KP_H1);
            H1.Reg_Ki = new Register(Controller102_Registers.KI_H1);
            H1.Reg_Kd = new Register(Controller102_Registers.KD_H1);
            H1.Reg_FFW = new Register(Controller102_Registers.FEED_FORWARD_COMPENSATION_H1);
            H1.Reg_TemperatureSetFlag = new Register(Controller101_Registers.TEMPERATURE_SET_FLAG_H1);
            H1.SetRegisters();

            //Add to Involved Axes using CNCA
            Controller0.CNCA.InvolvedAxes.AddRange(new List<Axis> { X1, Y1 });
            Controller0.CNCB.InvolvedAxes.AddRange(new List<Axis> { X1, Y1 });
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
            T1 = ToolheadFactory.Instance.Create(new List<AgitoMainAxis> { X1, Y1, Z1 }, E1, H1, $"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.TOOLHEAD_1}");
            _toolHeads.Add(T1);
            T1._partFan = new SlowPWM(Messenger0,
                                new Register(Controller101_Registers.PART_FAN_T1_ENABLE),
                                new Register(Controller101_Registers.PART_FAN_T1_DUTY));
            T1.Reg_StartTouchRoutine = new Register(Controller101_Registers.START_TOUCH_ROUTINE_T1);
            T1.Reg_TouchDone = new Register(Controller101_Registers.TOUCH_DONE_T1);
            T1.Reg_TouchSample = new Register(Controller101_Registers.SAMPLE_T1);
            T1.TriggerDistance = MachineParameters.TriggerDistance_T1;
            T1.Reg_HozzleCTE_Num = new Register(Controller101_Registers.HOZZLE_CTE_NUM_T1);
            T1.Reg_HozzleCTE_Den = new Register(Controller101_Registers.HOZZLE_CTE_DEN_T1);


        }

    }
}
