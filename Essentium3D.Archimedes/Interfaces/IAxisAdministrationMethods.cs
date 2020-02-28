using Essentium3D.HAL.Builder.Wrapper;

namespace Essentium3D.Archimedes.Interfaces
{
    public interface IAxisAdministrationMethods
    {
        
        void PowerOff(Axis axis);
        void PowerOn(Axis axis);
        void ReadRegister(Axis axis);
        void WriteRegister(Axis axis, int register, string message);
        void ReadPosition(Axis axis);
        void ReadVelocity(Axis axis);
        void ReadErrors(Axis axis);
        void ReadStatus(Axis axis);
        void Reset(Axis axis);
        void SetPosition(Axis axis, int position);
    }
}
