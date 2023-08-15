using CommonApp.Events;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Interfaces.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Services
{
    public class AdvanceService : IAdvanceService
    {
        private readonly IHse240 _controller;
        private readonly IServiceProvider _serviceProvider;

        public AdvanceService(IHse240 controller, IServiceProvider serviceProvider)
        {
            _controller = controller;
        }

        public Task Extrude(double Velocity, double Distance)
        {
            throw new NotImplementedException();
        }

        private AxisId getAgisxID(JogDirection jogDirection) {
            
            switch (jogDirection)
            {
                case JogDirection.XLess:
                case JogDirection.Xplus:
                    return AxisId.X0;
                case JogDirection.YLess:
                case JogDirection.YPlus:
                    return AxisId.Y0;
                case JogDirection.ZLess:
                case JogDirection.ZPlus:
                    return AxisId.Z1;
            }
            return AxisId.X1;
        }

        private Directions getDirections(JogDirection jogDirection)
        {

            switch (jogDirection)
            {
                case JogDirection.YPlus:
                case JogDirection.Xplus:
                case JogDirection.ZPlus:
                    return Directions.POSITIVE;
                case JogDirection.YLess:
                case JogDirection.XLess:
                case JogDirection.ZLess:
                    return Directions.NEGATIVE;
            }
            return Directions.POSITIVE;
        }

        public async Task Jog(JogDirection jogDirection, double Distance)
        {
            AxisId id = getAgisxID(jogDirection);
            Directions direction= getDirections(jogDirection);
            await _controller.JogDistance(id, direction, Distance);
        }

        public Task MoveToPosition(double X, double Y, double Z)
        {
            throw new NotImplementedException();
        }

        public Task Retract(double Velocity, double Distance)
        {
            throw new NotImplementedException();
        }
    }
}
