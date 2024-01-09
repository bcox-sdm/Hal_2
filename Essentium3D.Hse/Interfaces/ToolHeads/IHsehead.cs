using Essentium3D.Support.Interfaces;
using System.Collections.Generic;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces.Settings;

namespace Essentium3D.Hse.Interfaces.ToolHeads
{
    public interface IHsehead : IToolhead
    {
        IHseToolheadSettings Settings { get; }
        int ID { get; }
        IHeater Heater { get; }
        IPulseWidthModulation PartFan { get; set; }
        double Speed { get; }
        double TriggerDistance { get; set; }
        Dictionary<ParkOptions, double[]> ParkParameters { get; set; }
        IDigitalInput TouchSensor { get; }
        IDigitalInput HozzleSafetyStatus { get; }
        IDigitalOutput HozzleSafetyRelayClose { get; set; }
        IDigitalOutput HozzleSafetyRelayOpen { get; set; }
        double[] Offsets { get; set; }
        bool IsInMotion { get; }
        bool IsHoming { get; }
        bool IsHomeSuccessful { get; }
        double MappingXStart { get; set; }
        double MaxExtruderErrorMMDefault { get; set; }
        double MaxExtruderErrorMMPrinting { get; set; }
        //double[] BedXLimits { get; set; }
        //double[] BedYLimits { get; set; }
    }
}
