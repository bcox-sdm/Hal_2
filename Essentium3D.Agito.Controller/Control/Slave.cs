//#define h2

using AAComm.Services;
using AAComm.Shared;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.ErrorHandler.Connection;
using Essentium3D.Agito.Wrapper.Axis;
using System;
using System.Collections.Generic;
using Essentium3D.Agito.Messaging.Interfaces;
using Essentium3D.Agito.Messaging.Messages.Abstract;
using Essentium3D.Agito.Wrapper.Controllers;

namespace Essentium3D.Agito.Wrapper.Control
{
    public class Slave : IMessageConsumer
    {

        private Ci_Master _controller;
        private int _homingAxesValid=0;
        private static readonly Dictionary<string, string> SlaveRegisters = new Dictionary<string, string>()
            {

                {"AxesValid",           "AGenData[1]"},
                {"AxesReset",           "AGenData[2]"},
                {"TempRef_H1",          "AGenData[301]"},
                {"TempRef_H2",          "AGenData[302]"},
                {"SyncAxes",            "AGenData[750]"},
                {"HomeAxes",            "AGenData[769]"},
                {"Temp_H1",             "CUserParam[1]"},
                {"TempErr_H1",          "CUserParam[2]"},
                {"TempIntegral_H1",     "CUserParam[3]"},
                {"TempDiff_H1",         "CUserParam[4]"},
                {"TempKP_H1",           "CUserParam[5]"},
                {"TempKI_H1",           "CUserParam[6]"},
                {"TempKD_H1",           "CUserParam[7]"},
                {"TempPIDOut_H1",       "CUserParam[8]"},
                {"TempErrPrev_H1",      "CUserParam[9]"},
#if h2
                {"Temp_H2",                    "CUserParam[021]"},
                {"TempErr_H2",                 "CUserParam[022]"},
                {"TempIntegral_H2",            "CUserParam[023]"},
                {"TempDiff_H2",                "CUserParam[024]"},
                {"TempKP_H2",                  "CUserParam[025]"},
                {"TempKI_H2",                  "CUserParam[026]"},
                {"TempKD_H2",                  "CUserParam[027]"},
                {"TempPIDOut_H2",              "CUserParam[028]"},
                {"TempErrPrev_H2",             "CUserParam[029]"},

#endif                
            };
        private static readonly string _name = typeof(Slave).Name.ToString();


        public Slave(Ci_Master controller)
        {
            _controller = controller;
        }
        public string Name
        {
            get { return _name; }
        }
        public A AxisZ2 { get { return _controller.AxisA; } }
        public B AxisZ3 { get { return _controller.AxisB; } }
        public C AxisH { get { return _controller.AxisC; } }

        public void SyncAxes(bool value)
        {
            _controller.SendRegister(SlaveRegisters["SyncAxes"] + $"= {Convert.ToInt32(value)}");
        }


        public bool Connect()
        {
            try
            {
                return _controller.Connect(typeof(Slave).Name.ToString());
            }
            catch (AAConnectionException ex)
            {
                return false;
            }
        }
        public bool IsConnected()
        {
            return _controller.Connected;
        }
        public string GetIpAddress()
        {
            return _controller.IpAddress;
        }
        public void KillAll()
        {
            AxisZ2.Stop();
            AxisZ2.Motor(OnOff.OFF);

            AxisZ3.Stop();
            AxisZ3.Motor(OnOff.OFF);

            AxisH.Stop();
            AxisH.Motor(OnOff.OFF);
        }
        public AllStatData AllStatData()
        {
            return _controller.AllStat;
        }
        public bool StopAll()
        {
            if (IsConnected())
            {

                AxisZ2.Stop();
                AxisZ3.Stop();
                AxisH.Stop();

            }
            Console.WriteLine($"Imposible StopAll because { _name } is not coneccted ");
            return true;
        }
        public void ResetAxes()
        {
            while (_homingAxesValid == 0)
            {
                _controller.SendRegister(AxesValidFunction, SlaveRegisters["AxesReset"] + "=1");
                System.Threading.Thread.Sleep(500);
            }
            _homingAxesValid = 0;

        }

        private void AxesValidFunction(object arg1, AACommEventArgs arg2)
        {
            _controller.SendRegister(OnAxesValidIsCalled, SlaveRegisters["AxesValid"]);
        }

        private void OnAxesValidIsCalled(object arg1, AACommEventArgs arg2)
        {
            if (!arg2.IsError)
            {
                _homingAxesValid = Convert.ToInt32(arg2.MsgReceived);
            }
        }

        internal void HomeAxes()
        {
            while (_homingAxesValid == 0)
            {
                _controller.SendRegister(AxesValidFunction, SlaveRegisters["HomeAxes"] + "=1");
                System.Threading.Thread.Sleep(500);
            }

            _homingAxesValid = 0;
        }

        private void OnCheckHomeIsCalled(object arg1, AACommEventArgs arg2)
        {
            throw new NotImplementedException();
        }

        public void AllCheckHome()
        {

            if (!AxisZ2.Homing)
                AxisZ2.CheckHome();

            if (!AxisZ3.Homing)
                AxisZ3.CheckHome();
            while (!AxisZ2.Homing && !AxisZ3.Homing)
            {
                System.Threading.Thread.Sleep(100);
            }

        }
        public void AllMotors(OnOff state)
        {
            Console.WriteLine("----------------------------------------------");
            Console.WriteLine($"{this.Name.ToString()} Motors turning {state.ToString()}");

            TimerForAxisStatus(AxisZ2, state);
            TimerForAxisStatus(AxisZ3, state);
            TimerForAxisStatus(AxisH, state);

        }
        private void TimerForAxisStatus(Base axis, OnOff state)
        {
            axis.Motor(state);
            System.Threading.Thread.Sleep(100);
            while (axis.Status != state)
            {
                System.Threading.Thread.Sleep(100);
            }
        }

        public void Disconnect()
        {
            _controller.Disconnect();
        }

        public void CloserServer()
        {
            _controller.CloserServer();
        }

        public bool AllCheckFaults()
        {
            Console.WriteLine($"CheckFault in Slave starting...");

            AxisZ2.CheckFault();
            AxisZ3.CheckFault();
            AxisH.CheckFault();

            return true;


        }

        public void ConsumePublishedMessage(Message message)
        {
            throw new NotImplementedException();
        }
    }
}
