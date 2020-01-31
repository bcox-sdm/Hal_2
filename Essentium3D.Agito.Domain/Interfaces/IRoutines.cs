namespace Essentium3D.Agito.Domain.Interfaces
{
    public interface IRoutines
    {
        bool IsHoming { get; }
        bool IsJogging { get; set; }
        bool IsParking { get; set; }
        bool IsPrinting { get; set; }
        void Connect();
        dynamic CurrentValues();
        void Disconnect();
        void EJogDistance(Directions direction);
        void EJogVelocity(Directions direction);
        void Halt();
        void Home();
        void Hozzle(bool value);
        void KillAll();
        void Park();
        bool PermitABL();
        bool PermitPark();
        bool PermitRunning();
        void PrepareMachine();
        void ResetAxes();
        void SetFileDirectory(string fileDirectory);
        void SetFileName(string fileDirectory, string fileName);
        void SetHozzleRefTemp(double temp);
        void SetHozzleTargetTemp(double temp);
        void SetJogEDistance(double distance);
        void SetJogEVelocity(double velocity);
        void SetJogXYDistance(double distance);
        void SetJogXYVelocity(double velocity);
        void SetJogZDistance(double distance);
        void SetJogZVelocity(double velocity);
        void StartCNC();
        void Stop();
        void TurningOff();
        void XJogDistance(Directions direction);
        void XJogVelocity(Directions direction);
        void YJogDistance(Directions direction);
        void YJogVelocity(Directions direction);
        void ZJogDistance(Directions direction);
        void ZJogVelocity(Directions direction);
    }
}