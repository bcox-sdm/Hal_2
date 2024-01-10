using Essentium3D.Support.Interfaces;
using System.Collections.Generic;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces.Settings;

namespace Essentium3D.Hse.Interfaces.ToolHeads
{
    public interface IHsehead : IToolhead
    {
        IHeater Heater { get; }
        IPulseWidthModulation PartFan { get; set; }
        double TriggerDistance { get; set; }
        IDigitalInput TouchSensor { get; }
        IDigitalInput HozzleSafetyStatus { get; }
        IDigitalOutput HozzleSafetyRelayClose { get; set; }
        IDigitalOutput HozzleSafetyRelayOpen { get; set; }
        double MappingXStart { get; set; }
        double MaxExtruderErrorMMDefault { get; set; }
        double MaxExtruderErrorMMPrinting { get; set; }
    }
}
