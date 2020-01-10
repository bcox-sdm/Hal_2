using Essentium.Converter;
using Essentium.Converter.Agito;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Wrapper.Control;
using Essentium3D.Agito.Wrapper.Controllers;
using Essentium3D.PrinterHandler.Domain;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace Essentium3D.Agito.PrintControllers
{
    public class JALOPYPrintController
    {
        private static JALOPYPrintController _instance;
        private static Master _master;
        private static Slave _slave;
        private static FullImageContract _contract;
        private static string _fileName;
        private static string _pathName;

        private JALOPYPrintController()
        {
            _master = new Master(new Ci_Master(ConfigurationManager.AppSettings["MasterIpAddress"]));
            // TODO validate if axis is posible to rename in a biuldingpattern
            _slave = new Slave(new Ci_Master(ConfigurationManager.AppSettings["SlaveIpAddress"]));

            _contract = new FullImageContract();

        }

        public void StartCNC()
        {
            var converter = new FileProcessor($"{_pathName + _fileName}");
            _master.StartCNC(converter.Segments);
        }

        public bool PermitRunning()
        {
            return true;
        }

        public bool PermitPark()
        {
            return false;
        }

        public static void ReadFaults()
        {
        }

        public void TurningOff()
        {
            StopAll();
            KillAll();
        }

        public void StartHome()
        {
            _master.KillAll();

            Console.WriteLine("Homing...");
            _master.StartHome();
            _slave.HomeAxes();

            CheckHome();
        }

        private void CheckHome()
        {
            _master.AllCheckHome();
            _slave.AllCheckHome();

        }

        public void Disconect()
        {
            _master.Disconnect(); Console.WriteLine("Master Disconnected");
            _slave.Disconnect(); Console.WriteLine("Slave Disconnected");
        }


        public void PrepareMachine()
        {
            _master.AllMotors(OnOff.ON);
            _slave.AllMotors(OnOff.ON);
            _slave.SyncAxes(true);
        }

        public static JALOPYPrintController Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new JALOPYPrintController();
                return _instance;
            }
        }



        public void StopAll()
        {
            if (_master.IsConnected())
                _master.StopAll();

            if (_slave.IsConnected())
                _slave.StopAll();

        }

        public static void SetFileName(string fileDirectory,string fileName)
        {
            _fileName = fileName;
            _pathName = fileDirectory;
        }

        public bool Connect()
        {
            if (_master.Connect() && _slave.Connect())
                return true;

            return false;
        }

        public static void SetJogZDistance(double distance)
        {
            _master.JogZDistance = Convert.ToInt32(distance);
        }

        public FullImageContract CurrentValues()
        {
            if (_master.IsConnected() && _slave.IsConnected())
            {
                var masterAllStat = _master.AllStatData();
                _contract.PositionX = masterAllStat.A.Pos;
                _contract.JogVelocityXY = masterAllStat.A.Vel_1;
                _contract.PositionY = masterAllStat.B.Pos;
                _contract.PositionZ1 = masterAllStat.C.Pos;
                _contract.PositionE = masterAllStat.D.Pos;
                _contract.HozzleTemperature = _master.HozzleTemperature;
                _contract.HozzleTargetTemperature = _master.HozzleTemperature;
                _contract.JogDistanceXY = _master.JogDistance;
                _contract.JogVelocityE = masterAllStat.D.Vel_1;
                _contract.JogDistanceE = _master.JogEDistance;
                _contract.JogVelocityZ = masterAllStat.C.Vel_1;
                _contract.JogDistanceZ = _master.JogZDistance;


            }

            return _contract;
        }

        public static void SetFileDirectory(string fileDirectory)
        {
            _pathName = fileDirectory;
        }

        public void XJogDistance(Directions direction)
        {
            if (direction == Directions.POSITIVE) _master.AxisX.JogDistance(_master.JogDistance);
            else _master.AxisX.JogDistance(-_master.JogDistance);
        }

        public void YJogDistance(Directions direction)
        {
            if (direction == Directions.POSITIVE) _master.AxisY.JogDistance(_master.JogDistance);
            else _master.AxisY.JogDistance(-_master.JogDistance);
        }

        public void ZJogDistance(Directions direction)
        {
            if (direction == Directions.POSITIVE) _master.AxisZ.JogDistance(_master.JogDistance);
            else _master.AxisZ.JogDistance(-_master.JogDistance);
        }

        public void EJogDistance(Directions direction)
        {
            if (direction == Directions.POSITIVE) _master.AxisE.JogDistance(_master.JogDistance);
            else _master.AxisE.JogDistance(-_master.JogDistance);
        }

        public static void Hozzle(bool value)
        {
            if (value) _slave.AxisH.Motor(OnOff.ON);
            else _slave.AxisH.Motor(OnOff.OFF);
        }

        public void XJogVelocity(Directions direction)
        {
            _master.AxisX.JogVelocity(direction);
        }

        public void YJogVelocity(Directions direction)
        {
            _master.AxisY.JogVelocity(direction);
        }

        public static void SetHozzleTargetTemp(double temp)
        {
        }

        public static void SetHozzleRefTemp(double temp)
        {
        }


        public static void KillAll()
        {
            if (_master.IsConnected())
                _master.KillAll();
            if (_slave.IsConnected())
                _slave.KillAll();
        }

        public void SetDefaultValues(List<DefaultValue> defaultVaules)
        {
            Console.WriteLine("Set Default Values");
            Console.WriteLine("--------------------------------------");

            SetJogXYDistance(Convert.ToInt32(defaultVaules.FirstOrDefault(x => x.Property == "JogDist").Value));
            SetJogXYVelocity(Convert.ToInt32(defaultVaules.FirstOrDefault(x => x.Property == "JogVel").Value));

            SetJogZVelocity(Convert.ToInt32(defaultVaules.FirstOrDefault(x => x.Property == "JogZVel").Value));
            SetJogZDistance(Convert.ToInt32(defaultVaules.FirstOrDefault(x => x.Property == "JogDist").Value));

            SetJogEDistance(Convert.ToInt32(defaultVaules.FirstOrDefault(x => x.Property == "JogEDist").Value));
            SetJogEVelocity(Convert.ToInt32(defaultVaules.FirstOrDefault(x => x.Property == "JogEVel").Value));
        }

        public static void AllCheckFaults()
        {
            _master.AllCheckFaults();
            _slave.AllCheckFaults();
        }
        public void ResetAxes()
        {
            Console.WriteLine($"ResetAxes starting...");
            _master.ResetAxes();
            _slave.ResetAxes();

        }
        public static void SetJogEDistance(double distance)
        {
            _master.JogEDistance = Convert.ToInt32(distance);
            Console.WriteLine($"JogDistace(E) = {distance}");
        }
        public static void SetJogXYDistance(double distance)
        {
            Console.WriteLine($"JogDistance(X,Y) = {distance}");
            _master.JogDistance = Convert.ToInt32(distance);

        }
        public static void SetJogXYVelocity(double velocity)
        {
            Console.WriteLine($"JogVelocity(X,Y) = {velocity}");
            _master.JogVelocity = velocity;

        }
        public static void SetJogZVelocity(double velocity)
        {
            Console.WriteLine($"JogVelocity(Z) = {velocity}");
            _master.AxisZ.Velocity(Convert.ToInt32(velocity));
        }
        public static void SetJogEVelocity(double velocity)
        {
            Console.WriteLine($"JogVelocity(E) = {velocity}");
            _master.AxisE.Velocity(Convert.ToInt32(velocity));

        }

    }
}
