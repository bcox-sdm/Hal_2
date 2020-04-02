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
        void SetDistance(string id, double distance);
        void SetHozzleRefTemp(double temp);
        void SetHozzleTargetTemp(double temp);
        void SetVelocity(string id, double velocity);
        void StartCNC();
        void StopAll();
        void TurningOff();
        void Stop(string axisId);
    }
}