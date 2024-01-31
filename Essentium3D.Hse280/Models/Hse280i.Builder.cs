using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse280.Models;
using Essentium3D.Hse280.Settings;
using System;
using System.Collections.Generic;
using System.Threading;

namespace Essentium3D.Hse280.Models
{
    public partial class Hse280iProduct
    {
        //private string configFilePath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}";
        //private string axisFilePath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}{HSEFilePaths.AGITO_FOLDER}{HSEFilePaths.AXES_FOLDER}";

        public override Dictionary<string, Version> GetVersions()
        {
            var versions = new Dictionary<string, Version>();
            if (IsConnected)
            {
                versions.Add("Controller101", Controller101.FirmwareVersion);
                versions.Add("Controller103", Controller103.FirmwareVersion);
                versions.Add("EssentiumFunction", GetEssentiumFirmwareVersion());
                versions.Add("UserPrograms101", Controller101.UPManager.GetVersion());
                versions.Add("UserPrograms103", Controller101.UPManager.GetVersion());
            }

            return versions;
        }
        public override void CreateAxes()
        {
            base.CreateAxes();
            X1 = MainAxisFactory.Instance.Create($"{axisFilePath}{FileNames.X1}", Messenger101);
            Y1 = MainAxisFactory.Instance.Create($"{axisFilePath}{FileNames.Y1}", Messenger101);
            E1 = ExtruderFactory.Instance.Create($"{axisFilePath}{FileNames.E1}", Messenger101);
            H1 = HeaterFactory.Instance.Create($"{axisFilePath}{FileNames.H1}", Messenger103, Messenger101);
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

            E1.CncTarget = new Register(registers.Controller101.EXTRUDER_TARGET_E1);
            E1.CncKValue = new Register(registers.Controller101.EXTRUDER_KVALUE_E1);
            E1.CncMotionMode = new Register(registers.Controller101.EXTRUDER_MOTION_MODE_E1);
            E1.CncRatio = new Register(registers.Controller101.EXTRUDER_RATIO_E1);
            E1.CncSpeed = new Register(registers.Controller101.EXTRUDER_SPEED_E1);
            E1.CncSynchronizationEnabled = new Register(registers.Controller101.EXTRUDER_SYNCHRONIZATION_ENABLED_E1);
            E1.JamDetectionCounter = new Register(registers.Controller101.JAM_DETECTION_COUNTER_E1);
            E1.SetRegisters();

            H1.Reg_AboveTemperature = new Register(registers.Controller101.ABOVE_TEMPERATURE_H1);
            H1.Reg_MaxLimit = new Register(registers.Controller101.TEMPERATURE_MAX_LIMIT_H1);
            H1.Reg_MinLimit = new Register(registers.Controller101.TEMPERATURE_MIN_LIMIT_H1);
            H1.Reg_Temperature = new Register(registers.Controller101.TEMPERATURE_H1);
            H1.Reg_TemperatureReference = new Register(registers.Controller101.TEMPERATURE_REFERENCE_H1);
            H1.Reg_Kp = new Register(registers.Controller103.KP_H1);
            H1.Reg_Ki = new Register(registers.Controller103.KI_H1);
            H1.Reg_Kd = new Register(registers.Controller103.KD_H1);
            H1.Reg_FFW = new Register(registers.Controller103.FEED_FORWARD_COMPENSATION_H1);
            H1.Reg_TemperatureSetFlag = new Register(registers.Controller101.TEMPERATURE_SET_FLAG_H1);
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

            var settings = ToolheadT1Settings.Load($"{ConfigFilePath}{FilePaths.AGITO_FOLDER}{FileNames.TOOLHEAD_1}");
            T1 = new AgitoHse280Toolhead(new List<Axis> { X1, Y1, Z0 }, E1, H1, settings)
            {
                PartFan = new AgitoSlowPwm(Messenger101, new Register(registers.Controller101.PART_FAN_T1_ENABLE), new Register(registers.Controller101.PART_FAN_T1_DUTY))
            };
            T1.Reg_StartTouchRoutine = new Register(registers.Controller101.START_TOUCH_ROUTINE_T1);
            T1.Reg_TouchDone = new Register(registers.Controller101.TOUCH_DONE_T1);
            T1.Reg_TouchSample = new Register(registers.Controller101.SAMPLE_T1);
            T1.Reg_HozzleCTE_Num = new Register(registers.Controller101.HOZZLE_CTE_NUM_T1);
            T1.Reg_HozzleCTE_Den = new Register(registers.Controller101.HOZZLE_CTE_DEN_T1);

            ToolHeads.Add(T1);
        }

        public override bool UnloadToolhead(int toolheadId, double tempRef, double speed, double length, CancellationToken canToken)
        {
            throw new NotImplementedException();
        }

        public override bool LoadToolhead(int toolheadId, double tempRef, double speed, double length)
        {
            throw new NotImplementedException();
        }

        public override bool EnableHeaterAndWaitTemperature(int toolheadId, double tempRef)
        {
            throw new NotImplementedException();
        }

        public override bool EnableHeaterWithoutWaitToReachTemperature(int toolheadId, double tempRef)
        {
            throw new NotImplementedException();
        }
    }
}
