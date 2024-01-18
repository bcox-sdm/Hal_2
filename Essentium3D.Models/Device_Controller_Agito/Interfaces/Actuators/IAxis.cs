using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;

namespace Essentium3D.Hse.Interfaces
{
    public interface IAxis
    {
        PortId PortId { get; }
        AxisId ID { get; }
        bool IsInMotion { get; }
        public InTargetStatType InTargetStat { get; } //TODO: This is an Agito property not expected to be on all suppliers, need to remove or change
        double Position { get; }
        double Velocity { get; }
        double JumpVelocity { get; set; }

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
        int ConvertToCounts(double userUnits);
        double ConvertToUserUnits(int counts);
    }
}
