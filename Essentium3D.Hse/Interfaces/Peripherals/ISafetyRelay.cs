using Essentium3D.Support.Interfaces;

namespace Essentium3D.Hse.Interfaces.Peripherals
{
    public interface ISafetyRelay
    {
        /// <summary>
        /// Close the Relay for the Safety Hozzle
        /// </summary>
        void CloseSafetyRelay();
        /// <summary>
        /// Open the Relay for the Safety Hozzle
        /// </summary>
        void OpenSafetyRelay();
    }
}
