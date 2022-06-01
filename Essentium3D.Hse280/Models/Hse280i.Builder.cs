using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Models;
using Essentium3D.Hse280.Models;
using Essentium3D.Hse280.Settings;
using System.Collections.Generic;
using Essentium3D.HAL.Builder.Models;
using Essentium3D.HAL.Models;

namespace Essentium3D.Hse280.Models
{
    public partial class Hse280iProduct
    {
        //private string configFilePath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}";
        //private string axisFilePath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}{HSEFilePaths.AGITO_FOLDER}{HSEFilePaths.AXES_FOLDER}";

        public override void CreateAxes()
        {
            base.CreateAxes();
            X1 = MainAxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames280.X1}", Messenger101);
            Y1 = MainAxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames280.Y1}", Messenger101);
            E1 = ExtruderFactory.Instance.Create($"{axisFilePath}{HSEFileNames280.E1}", Messenger101);
            H1 = HeaterFactory.Instance.Create($"{axisFilePath}{HSEFileNames280.H1}", Messenger103, Messenger101);
        }

        public override void CreateAxesList()
        {
            base.CreateAxesList();

            Controller101Axes.AddRange(new List<Axis> { X1, Y1, E1 });
            Controller103Axes.AddRange(new List<Axis> { H1 });
            MainAxes.AddRange(new List<AgitoMainAxis> { X1, Y1 });
            Heaters.Add(H1);
            Extruders.Add(E1);
        }

        public override void CreateCncAxes()
        {
            base.CreateCncAxes();

            E1.CncTarget = new Register(Controller101_Registers280_DEPRICATED.EXTRUDER_TARGET_E1);
            E1.CncKValue = new Register(Controller101_Registers280_DEPRICATED.EXTRUDER_KVALUE_E1);
            E1.CncMotionMode = new Register(Controller101_Registers280_DEPRICATED.EXTRUDER_MOTION_MODE_E1);
            E1.CncRatio = new Register(Controller101_Registers280_DEPRICATED.EXTRUDER_RATIO_E1);
            E1.CncSpeed = new Register(Controller101_Registers280_DEPRICATED.EXTRUDER_SPEED_E1);
            E1.CncSynchronizationEnabled = new Register(Controller101_Registers280_DEPRICATED.EXTRUDER_SYNCHRONIZATION_ENABLED_E1);
            E1.JamDetectionCounter = new Register(Controller101_Registers280_DEPRICATED.JAM_DETECTION_COUNTER_E1);
            E1.SetRegisters();

            H1.Reg_AboveTemperature = new Register(Controller101_Registers280_DEPRICATED.ABOVE_TEMPERATURE_H1);
            H1.Reg_MaxLimit = new Register(Controller101_Registers280_DEPRICATED.TEMPERATURE_MAX_LIMIT_H1);
            H1.Reg_MinLimit = new Register(Controller101_Registers280_DEPRICATED.TEMPERATURE_MIN_LIMIT_H1);
            H1.Reg_Temperature = new Register(Controller101_Registers280_DEPRICATED.TEMPERATURE_H1);
            H1.Reg_TemperatureReference = new Register(Controller101_Registers280_DEPRICATED.TEMPERATURE_REFERENCE_H1);
            H1.Reg_Kp = new Register(Controller103_Registers280_DEPRICATED.KP_H1);
            H1.Reg_Ki = new Register(Controller103_Registers280_DEPRICATED.KI_H1);
            H1.Reg_Kd = new Register(Controller103_Registers280_DEPRICATED.KD_H1);
            H1.Reg_FFW = new Register(Controller103_Registers280_DEPRICATED.FEED_FORWARD_COMPENSATION_H1);
            H1.Reg_TemperatureSetFlag = new Register(Controller101_Registers280_DEPRICATED.TEMPERATURE_SET_FLAG_H1);
            H1.SetRegisters();

            //Add to Involved Axes using CNCA
            Controller101.CNCA.InvolvedAxes.AddRange(new List<Axis> { X1, Y1 });
            Controller101.CNCB.InvolvedAxes.AddRange(new List<Axis> { X1, Y1 });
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

            var settings = ToolHead280T1Settings.Load($"{ConfigFilePath}{HSEFilePaths280.AGITO_FOLDER}{HSEFileNames280.TOOLHEAD_1}");
            SlowPWM partFanT0 = new SlowPWM(Messenger101, new Register(Controller101_Registers280_DEPRICATED.PART_FAN_T1_ENABLE), new Register(Controller101_Registers280_DEPRICATED.PART_FAN_T1_DUTY));
            T1 = new AgitoToolhead280(new List<Axis> { X1, Y1, Z0 }, E1, H1, partFanT0, settings);
            T1.Reg_StartTouchRoutine = new Register(Controller101_Registers280_DEPRICATED.START_TOUCH_ROUTINE_T1);
            T1.Reg_TouchDone = new Register(Controller101_Registers280_DEPRICATED.TOUCH_DONE_T1);
            T1.Reg_TouchSample = new Register(Controller101_Registers280_DEPRICATED.SAMPLE_T1);
            T1.Reg_HozzleCTE_Num = new Register(Controller101_Registers280_DEPRICATED.HOZZLE_CTE_NUM_T1);
            T1.Reg_HozzleCTE_Den = new Register(Controller101_Registers280_DEPRICATED.HOZZLE_CTE_DEN_T1);

            _toolHeads.Add(T1);
        }
    }
}
