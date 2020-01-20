using Essentium3d.Agito.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using System;
using System.Configuration;

namespace Essentium3D.Agito.HAL
{
    public class JALOPYPrintController : IRoutines
    {
        private string _fileName;
        private Master _master;
        private string _pathName;
        private Slave _slave;
        public JALOPYPrintController()
        {
            _master = new Master(new Ci_Master(ConfigurationManager.AppSettings["MasterIpAddress"]));
            // TODO validate if axis is posible to rename in a biuldingpattern
            _slave = new Slave(new Ci_Master(ConfigurationManager.AppSettings["SlaveIpAddress"]));


        }

        public bool Connect()
        {
            if (_master.Connect() && _slave.Connect())
                return true;


            return false;
        }

        public dynamic CurrentValues()
        {
            if (_master.IsConnected() && _slave.IsConnected())
            {
                var masterAllStat = _master.AllStatData();

                return new
                {
                    PositionX = masterAllStat.A.Pos,
                    JogVelocityXY = masterAllStat.A.Vel_1,
                    PositionY = masterAllStat.B.Pos,
                    PositionZ1 = masterAllStat.C.Pos,
                    PositionE = masterAllStat.D.Pos,
                    _master.HozzleTemperature,
                    HozzleTargetTemperature = _master.HozzleTemperature,
                    JogDistanceXY = _master.JogDistance,
                    JogVelocityE = masterAllStat.D.Vel_1,
                    JogDistanceE = _master.JogEDistance,
                    JogVelocityZ = masterAllStat.C.Vel_1,
                    JogDistanceZ = _master.JogZDistance,
                };
            }

            return null;
        }

        public void Disconnect()
        {
            _master.Disconnect(); Console.WriteLine("Master Disconnected");
            _slave.Disconnect(); Console.WriteLine("Slave Disconnected");
        }

        public void EJogDistance(Directions direction)
        {
            if (direction == Directions.POSITIVE) _master.AxisE.JogDistance(_master.JogDistance);
            else _master.AxisE.JogDistance(-_master.JogDistance);
        }

        public void Home()
        {
            _master.KillAll();

            Console.WriteLine("Homing...");
            _master.StartHome();
            _slave.HomeAxes();

            CheckHome();
        }

        public void Hozzle(bool value)
        {
            if (value) _slave.AxisH.Motor(OnOff.ON);
            else _slave.AxisH.Motor(OnOff.OFF);
        }

        public void KillAll()
        {
            if (_master.IsConnected())
                _master.KillAll();
            if (_slave.IsConnected())
                _slave.KillAll();
        }

        public bool PermitPark()
        {
            return false;
        }

        public bool PermitRunning()
        {
            return true;
        }

        public void PrepareMachine()
        {
            _master.AllMotors(OnOff.ON);
            _slave.AllMotors(OnOff.ON);
            _slave.SyncAxes(true);
        }

        public void ResetAxes()
        {
            Console.WriteLine($"ResetAxes starting...");
            _master.ResetAxes();
            _slave.ResetAxes();

        }

        public void SetFileDirectory(string fileDirectory)
        {
            _pathName = fileDirectory;
        }

        public void SetFileName(string fileDirectory, string fileName)
        {
            _fileName = fileName;
            _pathName = fileDirectory;
        }

        public void SetHozzleRefTemp(double temp)
        {
        }

        public void SetHozzleTargetTemp(double temp)
        {
        }

        //    SetJogEDistance(Convert.ToInt32(defaultVaules.FirstOrDefault(x => x.Property == "JogEDist").Value));
        //    SetJogEVelocity(Convert.ToInt32(defaultVaules.FirstOrDefault(x => x.Property == "JogEVel").Value));
        //}
        public void SetJogEDistance(double distance)
        {
            _master.JogEDistance = Convert.ToInt32(distance);
            Console.WriteLine($"JogDistace(E) = {distance}");
        }

        public void SetJogEVelocity(double velocity)
        {
            Console.WriteLine($"JogVelocity(E) = {velocity}");
            _master.AxisE.Velocity(Convert.ToInt32(velocity));

        }

        //    SetJogZVelocity(Convert.ToInt32(defaultVaules.FirstOrDefault(x => x.Property == "JogZVel").Value));
        //    SetJogZDistance(Convert.ToInt32(defaultVaules.FirstOrDefault(x => x.Property == "JogDist").Value));
        public void SetJogXYDistance(double distance)
        {
            Console.WriteLine($"JogDistance(X,Y) = {distance}");
            _master.JogDistance = Convert.ToInt32(distance);

        }

        //    SetJogXYDistance(Convert.ToInt32(defaultVaules.FirstOrDefault(x => x.Property == "JogDist").Value));
        //    SetJogXYVelocity(Convert.ToInt32(defaultVaules.FirstOrDefault(x => x.Property == "JogVel").Value));
        public void SetJogXYVelocity(double velocity)
        {
            Console.WriteLine($"JogVelocity(X,Y) = {velocity}");
            _master.JogVelocity = velocity;

        }

        public void SetJogZDistance(double distance)
        {
            _master.JogZDistance = Convert.ToInt32(distance);
        }

        //public void SetDefaultValues(List<DefaultValue> defaultVaules)
        //{
        //    Console.WriteLine("Set Default Values");
        //    Console.WriteLine("--------------------------------------");
        public void SetJogZVelocity(double velocity)
        {
            Console.WriteLine($"JogVelocity(Z) = {velocity}");
            _master.AxisZ.Velocity(Convert.ToInt32(velocity));
        }

        public void StartCNC()
        {
            
#warning: 'Hard Coded Conversion from UserProgram to Segments'
            //var converter = new FileProcessor($"{_pathName + _fileName}");
            _master.StartCNC(UserProgram.ConvertToSegments($"{_pathName + _fileName}"));
        
        }
        public void Stop()
        {
            if (_master.IsConnected())
                _master.StopAll();

            if (_slave.IsConnected())
                _slave.StopAll();

        }

        public void TurningOff()
        {
            Stop();
            KillAll();
        }
        public void XJogDistance(Directions direction)
        {
            if (direction == Directions.POSITIVE) _master.AxisX.JogDistance(_master.JogDistance);
            else _master.AxisX.JogDistance(-_master.JogDistance);
        }

        public void XJogVelocity(Directions direction)
        {
            _master.AxisX.JogVelocity(direction);
        }

        public void YJogDistance(Directions direction)
        {
            if (direction == Directions.POSITIVE) _master.AxisY.JogDistance(_master.JogDistance);
            else _master.AxisY.JogDistance(-_master.JogDistance);
        }

        public void YJogVelocity(Directions direction)
        {
            _master.AxisY.JogVelocity(direction);
        }

        public void ZJogDistance(Directions direction)
        {
            if (direction == Directions.POSITIVE) _master.AxisZ.JogDistance(_master.JogDistance);
            else _master.AxisZ.JogDistance(-_master.JogDistance);
        }

        public void Halt()
        {
            _master.StopAll();
        }

        public void ZJogVelocity(Directions direction)
        {
            _master.AxisZ.JogVelocity(direction);
        }

        public void EJogVelocity(Directions direction)
        {
            _master.AxisE.JogVelocity(direction);
        }

        public void Park()
        {
            throw new NotImplementedException();
        }

        public bool IsPrinting { get; set; }
        public bool IsHoming { get; set; }
        public bool IsJogging { get; set; }
        public bool IsParking { get; set; }

        public bool PermitABL()
        {
            throw new NotImplementedException();
        }

        private void CheckHome()
        {
            _master.AllCheckHome();
            _slave.AllCheckHome();

        }
    }
}
