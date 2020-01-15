using AAComm.Shared;
using Essentium3d.Agito.Segments;
using Essentium3D.Agito.Core.Axis;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.ErrorHandler.Connection;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.Agito.HAL
{
    public class Master
    {
        private static Ci_Master _controller;
        private static readonly Dictionary<string, string> _register = new Dictionary<string, string>()
            {

                {"AxesValid",           "AGenData[1]"},
                {"AxesReset",           "AGenData[2]"},
                {"ExtSyncEnable",       "AGenData[102]" },
                {"ExtMotionMode",       "AGenData[103]"},
                {"Ext_c_ratio",         "AGenData[120]"},
                {"TempRef_H1",          "AGenData[301]"},
                {"AtTemp_H1",           "AGenData[203]"},
                {"Temp_H1",             "AGenData[206]"},
                {"TempMax_H1",          "AGenData[207]"},
                {"TempMin_H1",          "AGenData[208]"},
                {"TXBuffer",            "AGenData[300]"},
                {"K_Value",             "AGenData[700]"},
                {"PrevCNCVel",          "AGenData[701]"}

            };

        public Master(Ci_Master controller)
        {
            _controller = controller;
        }

        internal void StartCNC(List<CNCSegment> segments)
        {
            InitializeRoutineCNC();
            PreparePushSegments(segments);
            _controller.CNC.StepMode = false;
            while (_controller.CNC.Sending)
            {
                System.Threading.Thread.Sleep(100);
            }
            Start();
        }

        private void PreparePushSegments(List<CNCSegment> segments)
        {
            int freeMemory = _controller.CNC.FreeSpace;
            while (segments.Any())
            {
                int speceNeeded = 0;
                var segmentsNew = segments.TakeWhile(x => (speceNeeded = speceNeeded + x.Parameters.Count + 3) < freeMemory).ToList();
                segments.RemoveRange(0, segmentsNew.Count);
                if (segmentsNew.Any())
                    PushMultipleSegment(segmentsNew);
            }
        }

        private static readonly string _name = typeof(Master).Name.ToString();

        public void Start()
        {
            AxisX.Motor(OnOff.ON);
            AxisX.MotionMode = MotionModeType.CNC;

            AxisY.Motor(OnOff.ON);
            AxisY.MotionMode = MotionModeType.CNC;

            AxisZ.Motor(OnOff.ON);
            AxisZ.MotionMode = MotionModeType.CNC;

            AxisX.Motion();
        }

        public string Name
        {
            get { return _name; }
        }
        public int JogDistance
        {
            get; set;
        }
        public int JogZDistance
        {
            get; set;
        }
        public int JogEDistance
        {
            get; set;
        }
        public double JogVelocity
        {
            set
            {
                AxisX.Velocity(Convert.ToInt32(value));
                AxisY.Velocity(Convert.ToInt32(value));
            }
        }
        public double? HozzleTemperature
        {
            get
            {
                // TODO: fix it with async functions
                //return Convert.ToDouble(_controller.GetRegister(_register["Temp_H1"])) / 1000;
                return 0;
            }
        }
        public A AxisX
        {
            get { return _controller.AxisA; }
        }
        public B AxisY
        {
            get { return _controller.AxisB; }
        }
        public C AxisZ
        {
            get { return _controller.AxisC; }
        }
        public D AxisE
        {
            get { return _controller.AxisE; }
        }


        public bool IsConnected()
        {
            return _controller.IsConnected;
        }
        public void AllCheckFaults()
        {
            Console.WriteLine($"CheckFault in Master starting...");

            AxisX.CheckFault();
            AxisY.CheckFault();
            AxisZ.CheckFault();
            AxisE.CheckFault();

        }
        public void StopAll()
        {
            if (IsConnected())
            {
                AxisX.Stop();
                AxisY.Stop();
                AxisZ.Stop();
                AxisE.Stop();
            }
            else
                Console.WriteLine($"Imposible StopAll because { Name } is not coneccted ");
        }
        public void KillAll()
        {
            if (IsConnected())
            {
                StopAll();
                AllMotors(OnOff.OFF);
            }
        }
        public void ResetAxes()
        {
            Console.WriteLine($"Reset Axes in Master");
            KillAll();
            AllMotors(OnOff.OFF);
        }
        public bool Connect()
        {
            try
            {
                if (_controller.Connect())
                    return true;
            }
            catch (AAConnectionException ex)
            {
            }
            return false;
        }
        public void StartHome()
        {
            AxisX.StartHome();
            AxisY.StartHome();
            AxisZ.StartHome();
        }
        public void AllCheckHome()
        {
            if (!AxisX.Homing)
                AxisX.CheckHome();

            if (!AxisY.Homing)
                AxisY.CheckHome();

            if (!AxisZ.Homing)
                AxisZ.CheckHome();

            while (!AxisX.Homing && !AxisY.Homing && !AxisZ.Homing)
            {
                System.Threading.Thread.Sleep(100);
            }
        }
        public void AllMotors(OnOff state)
        {
            Console.WriteLine("----------------------------------------------");
            Console.WriteLine($"{this.Name.ToString()} Motors turning {state.ToString()}");

            AxisX.Motor(state);
            AxisY.Motor(state);
            AxisZ.Motor(state);
            AxisE.Motor(state);

        }
        public void Disconnect()
        {
            _controller.Disconnect();

        }
        public void CloserServer()
        {
            _controller.CloserServer();
        }
        public void InitializeRoutineCNC()
        {
            _controller.CNC.Clear();
            PushInitialPositions();
        }
        public void PushSingleSegment(CNCSegment segment)
        {
            _controller.CNC.Push(segment);
        }
        public void PushMultipleSegment(List<CNCSegment> segments)
        {
            _controller.CNC.Push(segments);
        }
        private void PushInitialPositions()
        {
            int[] parameters = new int[] {
                AxisX.CalculateInitialPosition(),
                AxisY.CalculateInitialPosition(),
                AxisZ.CalculateInitialPosition()
            };
            var involvedAxes = new List<CNCAxisId>(){CNCAxisId.A, CNCAxisId.B, CNCAxisId.C};
            _controller.CNC.InitialPosition(involvedAxes, parameters);

        }
        public AllStatData AllStatData()
        {
            return _controller.AllStat;
        }

    }
}
