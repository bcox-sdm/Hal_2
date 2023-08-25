using Essentium3D.Internal.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Internal.Domain.Interfaces.Service
{
    public interface IAdvanceService
    {
        Task Jog(JogDirection jogDirection,double Distance);
        Task Extrude(double Velocity, double Distance, int toolHeadID);
        Task Retract(double Velocity, double Distance, int toolHeadID);
        Task MoveToPosition(double X, double Y,double Z);
        Task Home(HomeAxis homeAxis);
        Task UpdateT0Offset(double ammount, bool isIncrement);
        Task UpdateT1Offset(double ammount, bool isIncrement);
        Task ForceZposition(double newPosition);
    }
}
