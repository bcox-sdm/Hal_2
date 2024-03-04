using Essentium3D.Agito.Domain;

namespace Essentium3D.Hse.Interfaces
{
    public interface IExtruder : IAxis
    {
        double KValue { get; set; }
        bool NoFault { get; }
        /// <summary>
        /// Pop CNC registers so we continue a CNC routine after PTP mode
        /// </summary>
        void PopRegisters(bool usePTP = true);
        /// <summary>
        /// Push CNC registers so that they'll be preserved during PTP modes during
        /// pauses and routines
        /// </summary>
        void PushRegisters();
    }
}

