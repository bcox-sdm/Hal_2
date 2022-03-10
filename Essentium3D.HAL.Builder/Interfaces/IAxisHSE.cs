using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Enumerations;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IAxisHSE 
    {
        HSE_AxisID ID { get; }
        bool IsInMotion { get; }
        double Position { get; }
        double Velocity { get; }

        void MoveAbsolute(double position, double speed);
        void MoveRelative(Directions directions, double distance, double speed);
        void MoveRelativeRepetitive(Directions direction, double distance, double speed, int wait = 0);
        void SetPositionLimits(double revLim, double fwdLim);
        void SetMaxPositionError(double maxErr);
        void SetPosition(double homePosition);
        void Disable();
        void Enable();
        void JogVelocity(Directions direction, double speed);
        void Stop();
        void Abort();

        void Reset();
        void ClearErrors();
    }
}
