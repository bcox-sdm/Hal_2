using Essentium3D.Agito.ErrorHandler;
using System;

namespace Essentium3D.Agito.Domain.Interfaces
{
    public interface IRoutines
    {

        event EventHandler<AgitoWrapperEventArgs> WarningEvent;

        string FileDirectory { get; set; }
        string FileName { get; set; }
        bool IsHoming { get; }
        bool IsParking { get; }
        bool IsPrinting { get;  }
        void Connect();
        dynamic CurrentValues();
        void Disconnect();
        void Halt();
        void HomeAll();
        void Hozzle(bool value);
        bool IsJogging(string axisId);

        void Jog(string id, JogType jogType, Directions direction);
        void KillAll();
        void Park();
        bool PermitABL();
        bool PermitPark();
        bool PermitRunning();
        void PrepareMachine();
        void ResetAllAxes();
        void SetHozzleRefTemp(double temp);
        void SetHozzleTargetTemp(double temp);
        void StartCNC();
        void StopAll();
        void TurningOff();
        void Stop(string axisId);
        void SetXYDistance(double distance);
        void SetEDistance(double distance);
        void SetZDistance(double distance);
        void SetXYVelocity(double velocity);
        void SetZVelocity(double velocity);
        void SetEVelocity(double velocity);
    }
}