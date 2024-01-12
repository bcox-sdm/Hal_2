using Common.Events;
using Essentium3D.Hse.Enumerations;

namespace Essentium3D.Hse.Interfaces.Monitors
{
    public interface IControllerAlarm : IStatus, IAlarm
    {
        string ID { get; }
        ModelNames ModelName { get; }
        ControllerErrorCodes ControllerErrorCode { get; }

        /// <summary>
        ///     Compares the current Controller FW Version  to the expected Firmware version <\br>
        ///     and returns an indication of their relative values.
        /// </summary>
        /// <returns>
        ///      A signed integer that indicates the relative values of the two objects, as shown <\br>
        ///      in the following table.Return value Meaning Less than zero The current System.Version <\br>
        ///      object is a version before value. Zero The current System.Version object is the <\br>
        ///      same version as value. Greater than zero The current System.Version object is <\br>
        ///      a version subsequent to value. -or- value is null.
        /// </returns>
        int CheckFirmwareVersion();


        /// <summary>
        ///     Compares the current Controller UP Version  to the expected Firmware version <\br>
        ///     and returns an indication of their relative values.
        /// </summary>
        /// <returns>
        ///      A signed integer that indicates the relative values of the two objects, as shown <\br>
        ///      in the following table.Return value Meaning Less than zero The current System.Version <\br>
        ///      object is a version before value. Zero The current System.Version object is the <\br>
        ///      same version as value. Greater than zero The current System.Version object is <\br>
        ///      a version subsequent to value. -or- value is null.
        /// </returns>
        int CheckUserProgramVersion();

    }
}
