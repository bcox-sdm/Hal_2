using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Core;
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
