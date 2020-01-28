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


        public bool IsPrinting { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public bool IsHoming {
            get {
                if (_wrapper.Product.Controllers.SelectMany(x => x.AxesList).Any(x => x.Homing == false))
                    return false;
                return true;
            }
        }
        public bool IsJogging { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public bool IsParking { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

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
            throw new NotImplementedException();
        }

        public void EJogDistance(Directions direction)
        {
            throw new NotImplementedException();
        }

        public void EJogVelocity(Directions direction)
        {
            throw new NotImplementedException();
        }

        public void Halt()
        {
            Stop();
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

        public void KillAll()
        {
            ResetAxes();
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
        public void ResetAxes()
        {
            foreach (var ctrl in _wrapper.Product.Controllers)
            {
                if (ctrl.Order != 1)
                    ctrl.SendRegister($"{ctrl.GetRegisterCodeByName("AxesReset")}=1");
                else
                    ctrl.AxesList.ForEach(axis => _wrapper.AxisMethods.Reset(axis));
            }
        }

        public void SetFileDirectory(string fileDirectory)
        {
            throw new NotImplementedException();
        }

        public void SetFileName(string fileDirectory, string fileName)
        {
            throw new NotImplementedException();
        }

        public void SetHozzleRefTemp(double temp)
        {
            throw new NotImplementedException();
        }

        public void SetHozzleTargetTemp(double temp)
        {
            throw new NotImplementedException();
        }

        public void SetJogEDistance(double distance)
        {
            throw new NotImplementedException();
        }

        public void SetJogEVelocity(double velocity)
        {
            throw new NotImplementedException();
        }

        public void SetJogXYDistance(double distance)
        {
            throw new NotImplementedException();
        }

        public void SetJogXYVelocity(double velocity)
        {
            throw new NotImplementedException();
        }

        public void SetJogZDistance(double distance)
        {
            throw new NotImplementedException();
        }

        public void SetJogZVelocity(double velocity)
        {
            throw new NotImplementedException();
        }

        public void StartCNC()
        {
            throw new NotImplementedException();
        }

        public void Stop()
        {
            _wrapper.Product.Controllers.SelectMany(x => x.AxesList).ToList().ForEach(axis => _wrapper.AxisMethods.Stop(axis));
        }

        public void TurningOff()
        {
            throw new NotImplementedException();
        }

        public void XJogDistance(Directions direction)
        {
            throw new NotImplementedException();
        }

        public void XJogVelocity(Directions direction)
        {
            throw new NotImplementedException();
        }

        public void YJogDistance(Directions direction)
        {
            throw new NotImplementedException();
        }

        public void YJogVelocity(Directions direction)
        {
            throw new NotImplementedException();
        }

        public void ZJogDistance(Directions direction)
        {
            throw new NotImplementedException();
        }

        public void ZJogVelocity(Directions direction)
        {
            throw new NotImplementedException();
        }
    }
}
