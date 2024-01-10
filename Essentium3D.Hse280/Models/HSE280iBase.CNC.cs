using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse280.Settings;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
//using Essentium3D.Gnode;

namespace Essentium3D.Hse280.Models
{
    public partial class HSE280iBase
    {
        public override void StartCNC()
        {
            IsPaused = false;
            // File Conversion
            Logger.WriteDebug("Converting Gcode...");
            string fileToProcess = Path.Combine(FileDirectory, FileName);
            _gcodeSegmentStreamer = new GcodeSegmentStreamer(fileToProcess, ToolHeads.Cast<IToolhead>().ToList(), CncSettings, Codes); // JJF -- TAG-MCODE_TEST Codes is null error. CreateGcodes() not called yet in ProductBase

            // Buffer Preparation
            Controller101.CNCA.Clear();
            Controller101.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            _toolHeads.ForEach(t => t.Extruder.Enable());
            Logger.WriteDebug($"Initial Buffer size: {Controller101.CNCA.FreeSpace}, number of GCodeLines = {_gcodeSegmentStreamer.TotalGcodeLines}");
            _gcodeTotal = _gcodeSegmentStreamer.TotalGcodeLines;

            Logger.WriteDebug($"Downloading Segments...");
            FillBuffer(CncSettings.ComputerBufferSize);
            Logger.WriteDebug($"After Preload Buffer size: {Controller101.CNCA.FreeSpace}, number of Remaining Lines = {_gcodeSegmentStreamer.TotalGcodeLines - _gcodeSegmentStreamer.LastProcessedGcodeLine}");
            _toolHeads.ForEach(t => (t.Extruder as AgitoExtruder).ResetJamCounter());
            Controller101.CNCA.Start();
            Controller101.CNCA.Unpause();
        }

        public override void RestartCNC()
        {
            PopPrintState();
            PauseCNC();

            IsPaused = false;

            // Buffer Preparation (without clear)
            Controller101.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            _toolHeads.ForEach(t => t.Extruder.Enable());
            _toolHeads.ForEach(t => (t.Extruder as AgitoExtruder).ResetJamCounter());
            Controller101.CNCA.Start();

            foreach (HseToolheadBase t in _toolHeads)
            {
                t.Extruder.PopRegisters(usePTP: false);
            }

            Thread.Sleep(200);

            ResumeCNC();
        }

        public override void StopCNC()
        {
            EnableDynamicJogLimits = true;
            base.StopCNC();
        }

        public override void AbortCNC()
        {
            EnableDynamicJogLimits = true;
            base.AbortCNC();
        }

        public override void PauseCNC()
        {
            EnableDynamicJogLimits = true;
            base.PauseCNC();
        }

        public override void ResumeCNC()
        {
            EnableDynamicJogLimits = false;
            base.ResumeCNC();
        }  

        public void PopPrintState()
        {
            // Do XY motions first
            foreach (HseToolheadBase t in _toolHeads)
            {
                double xPos = _axesPrintPositions.Dequeue();
                double yPos = _axesPrintPositions.Dequeue();
                double hSet = _axesPrintPositions.Dequeue();

                // Heat up
                t.Heater.Enable = true;
                t.Heater.Setpoint = (hSet);

                // Move
                t.X.MoveAbsolute(xPos, XYSpeed);
                t.Y.MoveAbsolute(yPos, XYSpeed);

                Logger.WriteDebug($"Restored {t.ID}: X{xPos} Y{yPos} H{hSet}");
            }

            // Wait for everything
            foreach (HseToolheadBase t in _toolHeads)
            {
                SpinWait.SpinUntil(() => !t.IsInMotion, 60 * 1000);
                SpinWait.SpinUntil(() => IsHeaterAtTemp(5, (int)t.ID, (UserSettings as UserSettings).WaitForCooldownOnResume), 60 * 1000);
            }

            // Do Z motion last
            Z0.MoveAbsolute(_axesPrintPositions.Dequeue(), ZSpeed);
            SpinWait.SpinUntil(() => !Z0.IsInMotion, 60 * 1000);
        }

        public void ResetProgress()
        {
            _gcodeTotal = 0;
        }
    }
}
