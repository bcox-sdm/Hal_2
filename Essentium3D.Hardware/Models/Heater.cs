using CommonApp.Events;
using Common.GatedEvents;
using CommonApp;
using Essentium3D.IOBoard.IOBoardLib.Enums;

using System.Collections.Generic;

namespace Essentium3D.Hardware.Models
{
    public class Heater : IoBoardHeaterBase
    {
        public Heater(int id, GatedEventWithArgs<BoolArgs> EnabledEvent, GatedEventWithArgs<DoubleArgs> SetpointEvent, GatedEventWithArgs<DoubleArgs> TemperatureEvent) 
                    : base(Map(id), false, EnabledEvent, SetpointEvent, TemperatureEvent)
        {
        }

        private static HeaterChannel Map(int id)
        {
            return new Dictionary<int, HeaterChannel>()
            {
                [0] = HeaterChannel.IR1,
                [1] = HeaterChannel.IR2,
                [2] = HeaterChannel.InnerBed,
                [3] = HeaterChannel.OuterBed,
            }[id];
        }
    }
}