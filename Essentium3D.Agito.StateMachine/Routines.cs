using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Archimedes;
using System;
using System.Linq;

namespace Essentium3D.Agito.StateMachine
{
    public class Routines : IRoutines
    {
        private ArchimedesWrapper _wrapper;

        public Routines(ArchimedesWrapper wrapper)
        {
            _wrapper = wrapper;
        }

        public string FileDirectory { get; set; }
        public string FileName { get; set; }
        public bool IsHoming
        {
            get
            {
                if (_wrapper.Product.Controllers.SelectMany(x => x.AxesList).Where(x => x.GetType() != typeof(CNCAxis)).ToList().Any(x => x.HomingStat != HomingStat.HomingSuccessfully))
                    return false;
                return true;
            }
        }
        public bool IsJogging
        {
            get
            {
                if (_wrapper.Product.Controllers.SelectMany(x => x.AxesList)/*.Where(x => x.GetType() != typeof(CNCAxis))*/.ToList().Any(axis => axis.Jogging == true))
                    return true;
                return false;
            }
        }
        public bool IsParking { get => throw new NotImplementedException(); }
        public bool IsPrinting { get => throw new NotImplementedException(); }

        public bool CheckJog(string axisId)
        {
            var x = _wrapper.Product.Controllers.SelectMany(ctrl => ctrl.AxesList).Where(axis => axis.CNCName == axisId).FirstOrDefault();
            if (x.MotionStat != MotionStat.NotInMotion)
                return false;
            return true;
            
            
        }

        public void Connect()
        {
            _wrapper.ControllerMethods.Connect(_wrapper.Product.Controllers);
        }
        public dynamic CurrentValues()
        {
            throw new NotImplementedException();
        }
        public void Disconnect()
        {
            KillAll();
            _wrapper.ControllerMethods.Disconnect(_wrapper.Product.Controllers.Where(ctrl => ctrl.IsConnected).ToList());
        }
        public void Halt()
        {
            StopAll();
        }
        public void Home()
        {
            KillAll();

            _wrapper.Product.Controllers
                .Where(ctrl => ctrl.GetRegisterCodeByName("SyncAxes").Length > 0).ToList()
                .ForEach(ctrl => ctrl.SendRegister($"{ctrl.GetRegisterCodeByName("SyncAxes")}=0"));

            foreach (var ctrl in _wrapper.Product.Controllers)
                ctrl.AxesList
                    .Where(axis => (axis.GetType() != typeof(CNCAxis)) && (axis.HomingStat != HomingStat.HomingSuccessfully)).ToList()
                    .ForEach(axis => _wrapper.AxisMethods.Home(axis));
        }
        public void Hozzle(bool value)
        {
            throw new NotImplementedException();
        }
        public void Jog(string id, JogType jogType, Directions direction)
        {
            var axis = _wrapper.Product.Controllers.SelectMany(ctrl => ctrl.AxesList).Where(x => x.CNCName == id).FirstOrDefault();

            switch (jogType)
            {
                case JogType.DISTANCE:
                    _wrapper.AxisMethods.MoveRelative(axis, direction);
                    break;
                case JogType.VELOCITY:
                    _wrapper.AxisMethods.MoveVelocity(axis, direction);
                    break;
                default:
                    break;
            }

        }
        public void KillAll()
        {
            ResetAllAxes();
        }
        public void Park()
        {
            throw new NotImplementedException();
        }
        public bool PermitABL()
        {
            throw new NotImplementedException();
        }
        public bool PermitPark()
        {
            throw new NotImplementedException();
        }
        public bool PermitRunning()
        {
            throw new NotImplementedException();
        }
        public void PrepareMachine()
        {
            foreach (var ctrl in _wrapper.Product.Controllers)
                ctrl.AxesList.ForEach(axis => _wrapper.AxisMethods.PowerOn(axis));

            _wrapper.ControllerMethods.SyncAxes(_wrapper.Product.Controllers.Where(controller => controller.Order != 1).ToList(), true);

        }
        public void ResetAllAxes()
        {
            _wrapper.Product.Controllers
                .Where(ctrl => (ctrl.GetRegisterCodeByName("AxesReset").Length > 0) && ctrl.IsConnected).ToList()
                .ForEach(ctrl => ctrl.SendRegister($"{ctrl.GetRegisterCodeByName("AxesReset")}=1"));
        }
        public void SetDistance(string id, double distance)
        {
            var axis = _wrapper.Product.Controllers.SelectMany(ctrl => ctrl.AxesList).Where(x => x.CNCName == id).FirstOrDefault();
            _wrapper.AxisMethods.SetDistance(axis, distance);
        }
        public void SetHozzleRefTemp(double temp)
        {
            throw new NotImplementedException();
        }
        public void SetHozzleTargetTemp(double temp)
        {
            throw new NotImplementedException();
        }
        public void SetVelocity(string id, double velocity)
        {
            var axis = _wrapper.Product.Controllers.SelectMany(ctrl => ctrl.AxesList).Where(x => x.CNCName == id).FirstOrDefault();
            _wrapper.AxisMethods.SetVelocity(axis, velocity);
        }
        public void StartCNC()
        {
            // Load configuration file
            // SetInnitialPosition -> SendSegment
            // Convert gcode to segments
            // Start pushing segments
        }
        public void StopAll()
        {
            _wrapper.Product.Controllers.Where(x => x.IsConnected).SelectMany(x => x.AxesList).ToList().ForEach(axis => _wrapper.AxisMethods.Stop(axis));
        }
        public void TurningOff()
        {
            StopAll();
            KillAll();
        }

    }
}
