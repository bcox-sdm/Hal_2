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

        public string FileDirectory { get ; set ; }
        public string FileName { get ; set ; }
        public bool IsHoming
        {
            get
            {
                if (_wrapper.Product.Controllers.SelectMany(x => x.AxesList).Any(x => x.Homing == false))
                    return false;
                return true;
            }
        }
        public bool IsJogging { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public bool IsParking { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public bool IsPrinting { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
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
            _wrapper.ControllerMethods.Disconnect(_wrapper.Product.Controllers);
        }
        public void Halt()
        {
            StopAll();
        }
        public void Home()
        {
            KillAll();
            foreach (var ctrl in _wrapper.Product.Controllers)
            {
                if (ctrl.Order != 1)
                {
                    ctrl.SendRegister($"{ctrl.GetRegisterCodeByName("HomeAxes")}=1");
                }
                else {
                    ctrl.AxesList.ForEach(axis => _wrapper.AxisMethods.Home(axis));
                }
            }
        }
        public void Hozzle(bool value)
        {
            throw new NotImplementedException();
        }
        public void Jog(char id, JogType jogType, Directions direction)
        {
            var axis =_wrapper.Product.Controllers.SelectMany(ctrl => ctrl.AxesList).Where(x => x.CNCName == id.ToString()).FirstOrDefault();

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
            foreach (var ctrl in _wrapper.Product.Controllers)
            {
                if (ctrl.Order != 1)
                    ctrl.SendRegister($"{ctrl.GetRegisterCodeByName("AxesReset")}=1");
                else
                    ctrl.AxesList.ForEach(axis => _wrapper.AxisMethods.Reset(axis));
            }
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
            throw new NotImplementedException();
        }
        public void StopAll()
        {
            _wrapper.Product.Controllers.SelectMany(x => x.AxesList).ToList().ForEach(axis => _wrapper.AxisMethods.Stop(axis));
        }
        public void TurningOff()
        {
            throw new NotImplementedException();
        }

    }
}
