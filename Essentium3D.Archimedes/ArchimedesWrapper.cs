using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;

namespace Essentium3D.Archimedes
{
    public class ArchimedesWrapper :IRoutines
    {
        public SingleHeadHSE product { get;}
        public ArchimedesWrapper(SingleHeadHSE product)
        {
            this.product = product;
        }

        public AxisMethods AxisMethods { get { return AxisMethods.Instance; } }
        public ControllerMethods ControllerMethods { get { return ControllerMethods.Instance; } }

        public bool IsPrinting { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
        public bool IsHoming { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
        public bool IsJogging { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
        public bool IsParking { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }

        public void Connect()
        {
            ControllerMethods.Connect(product.Controllers);
        }

        public dynamic CurrentValues()
        {
            throw new System.NotImplementedException();
        }

        public void Disconnect()
        {
            throw new System.NotImplementedException();
        }

        public void EJogDistance(Directions direction)
        {
            throw new System.NotImplementedException();
        }

        public void Hozzle(bool value)
        {
            throw new System.NotImplementedException();
        }

        public void KillAll()
        {
            throw new System.NotImplementedException();
        }

        public bool PermitPark()
        {
            throw new System.NotImplementedException();
        }

        public bool PermitRunning()
        {
            throw new System.NotImplementedException();
        }

        public void PrepareMachine()
        {
            throw new System.NotImplementedException();
        }

        public void ResetAxes()
        {
            ControllerMethods.Instance.ResetAllAxes(product.Controllers);
        }

        public void SetFileDirectory(string fileDirectory)
        {
            throw new System.NotImplementedException();
        }

        public void SetFileName(string fileDirectory, string fileName)
        {
            throw new System.NotImplementedException();
        }

        public void SetHozzleRefTemp(double temp)
        {
            throw new System.NotImplementedException();
        }

        public void SetHozzleTargetTemp(double temp)
        {
            throw new System.NotImplementedException();
        }

        public void SetJogEDistance(double distance)
        {
            throw new System.NotImplementedException();
        }

        public void SetJogEVelocity(double velocity)
        {
            throw new System.NotImplementedException();
        }

        public void SetJogXYDistance(double distance)
        {
            throw new System.NotImplementedException();
        }

        public void SetJogXYVelocity(double velocity)
        {
            throw new System.NotImplementedException();
        }

        public void SetJogZDistance(double distance)
        {
            throw new System.NotImplementedException();
        }

        public void SetJogZVelocity(double velocity)
        {
            throw new System.NotImplementedException();
        }

        public void StartCNC()
        {
            throw new System.NotImplementedException();
        }

        public void Home()
        {
            throw new System.NotImplementedException();
        }

        public void Stop()
        {
            throw new System.NotImplementedException();
        }

        public void TurningOff()
        {
            throw new System.NotImplementedException();
        }

        public void XJogDistance(Directions direction)
        {
            throw new System.NotImplementedException();
        }

        public void XJogVelocity(Directions direction)
        {
            throw new System.NotImplementedException();
        }

        public void YJogDistance(Directions direction)
        {
            throw new System.NotImplementedException();
        }

        public void YJogVelocity(Directions direction)
        {
            throw new System.NotImplementedException();
        }

        public void ZJogDistance(Directions direction)
        {
            throw new System.NotImplementedException();
        }

        public void Halt()
        {
            throw new System.NotImplementedException();
        }

        public void ZJogVelocity(Directions direction)
        {
            throw new System.NotImplementedException();
        }

        public void EJogVelocity(Directions direction)
        {
            throw new System.NotImplementedException();
        }

        public void Park()
        {
            throw new System.NotImplementedException();
        }

        public bool PermitABL()
        {
            throw new System.NotImplementedException();
        }

        public bool CheckFaults()
        {
            throw new System.NotImplementedException();
        }
    }
}
