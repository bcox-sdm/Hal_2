using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Domain;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IControllerAlarm : IStatus, IAlarm
    {
        HSE_ControllerErrorCodes ControllerErrorCode { get; }

        /// <summary>
        ///     Compares the current Controller FW Version  to the expected Firmware version
        ///     and returns an indication of their relative values.
        /// </summary>
        /// <returns>
        ///      A signed integer that indicates the relative values of the two objects, as shown
        ///      in the following table.Return value Meaning Less than zero The current System.Version
        ///      object is a version before value. Zero The current System.Version object is the
        ///      same version as value. Greater than zero The current System.Version object is
        ///      a version subsequent to value. -or- value is null.
        /// </returns>
        int CheckFirmwareVersion();


        /// <summary>
        ///     Compares the current User Program Version to the expecter User Program version
        /// </summary>
        /// <returns>
        ///     True if expected version is equal to user program version
        /// </returns>
        bool CheckUserProgramVersion();

    }
}
