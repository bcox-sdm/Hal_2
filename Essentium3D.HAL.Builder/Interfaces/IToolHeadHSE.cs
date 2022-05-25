using Essentium3D.Agito.Domain;
using Essentium3D.Support.Interfaces;
using Essentium3D.HAL.Builder.Settings;

using System.Collections.Generic;
using Essentium3D.Hse.Enumerations;
using Essentium3D.HAL.Builder.Interfaces;

namespace Essentium3D.Hse.Interfaces
{
    public interface IToolHeadHSE
    {
        IToolHeadSettingsHse Settings { get; }
        HSE_ToolHeadID ID { get; }
        IHeaterHSE Heater { get; }
        IExtruderHSE Extruder { get; }
        IMainAxisHSE X { get; }
        IMainAxisHSE Y { get; }
        IMainAxisHSE Z { get; }
        IPulseWidthModulation PartFan { get; }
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
