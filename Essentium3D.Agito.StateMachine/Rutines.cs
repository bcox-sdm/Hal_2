using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Archimedes;
using System;

namespace Essentium3D.Agito.StateMachine
{
    public class Rutines : IRoutines
    {
        private ArchimedesWrapper _wrapper;

        public Rutines(ArchimedesWrapper wrapper)
        {
            _wrapper = wrapper;
        }


        public bool IsPrinting { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public bool IsHoming { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public bool IsJogging { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public bool IsParking { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public bool CheckFaults()
        {
            throw new NotImplementedException();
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
            throw new NotImplementedException();
        }

        public void Home()
        {
            throw new NotImplementedException();
        }

        public void Hozzle(bool value)
        {
            throw new NotImplementedException();
        }

        public void KillAll()
        {
            throw new NotImplementedException();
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
            throw new NotImplementedException();
        }

        public void ResetAxes()
        {
            _wrapper.ControllerMethods.ResetAllAxes(_wrapper.Product.Controllers);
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
            throw new NotImplementedException();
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
