using Common.Events;
using Essentium3D.Agito.Core;
using Essentium3D.Hse.Models;
using Essentium3D.Internal.Domain.Enums;
using System.Collections.Generic;

namespace Essentium3D.Hse240.Models
{
    internal class AxisAlarmsExtruder : AxisAlarms
    {
        public AxisAlarmsExtruder(ModelNames axisName, Axis axis, AgitoStatusItem<int> boardTemp) : base(axisName, axis, boardTemp)
        {
            CriticalStates = new Dictionary<HseEvents, MainState>();// Blank dictionary: No errors should be critical for the extruder to allow parking

            NonCriticalStates = new Dictionary<HseEvents, MainState>()
            {
                {HseEvents.AXES_CRITICAL_ERRORS, PrinterStates.AllStates & ~(MainState.SHUTTING_DOWN | MainState.INITIALIZING | MainState.DISCONNECTED | MainState.STANDBY |
                                                                             MainState.MAINTENANCE | MainState.PAUSED | MainState.ENABLING | MainState.COMMUTATING | MainState.CONNECTING)  },
                {HseEvents.AXES_NON_CRITICAL_ERROR, PrinterStates.AllStates & ~(MainState.SHUTTING_DOWN | MainState.INITIALIZING | MainState.DISCONNECTED | MainState.STANDBY |
                                                                             MainState.MAINTENANCE | MainState.PAUSED | MainState.ENABLING | MainState.COMMUTATING | MainState.CONNECTING)  },
                {HseEvents.AMPLIFIER_OVERHEAT, PrinterStates.AllStates | MainState.ENABLING | MainState.COMMUTATING },
            };
        }   
    }
}
