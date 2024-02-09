// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 

using System.Collections.Generic;
using CommonNet6.Models.Monitoring;
using CommonNet6.Settings;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Interfaces.Features;
using Essentium3D.Hse.Interfaces.Monitors;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Models.Features;
using Essentium3D.Support.Models;

namespace Essentium3D.Hse.Interfaces
{
    /// <remarks> This is Generic Machine</remarks>
    public interface IMachine : IEventHandling, IMachineStatus
    {
        /// <summary>
        /// Returns true if all controllers are connected
        /// </summary>
        bool IsConnected { get; }
        /// <summary>
        /// Returns true if printer aborted and not recovered
        /// </summary>
        bool IsAborted { get; }

        /// <summary>
        /// Returns true if any of the axis is in motion
        /// </summary>
        bool IsMoving { get; }
        /// <summary>
        /// Returns true if any of the axis is homing
        /// </summary>
        bool IsHoming { get; }
        /// <summary>
        /// Stores the default distance to move on a relative motion of X and Y
        /// </summary>
        double XYDistance { get; set; }
        /// <summary>
        /// Stores the default distance to move on a relative motion of Z
        /// </summary>
        double ZDistance { get; set; }
        /// <summary>
        /// Stores the default distance to move on a relative motion of E
        /// </summary>
        double EDistance { get; set; }
        /// <summary>
        /// Stores the default speed to move on X and Y
        /// </summary>
        double XYSpeed { get; set; }
        /// <summary>
        /// Stores the default speed to move on Z
        /// </summary>
        double ZSpeed { get; set; }
        /// <summary>
        /// Stores the default speed to move on E
        /// </summary>
        double ESpeed { get; set; }
        HardwareCollection HardwareDevices { get; }
        /// <summary>
        /// Returns true if any of the axis in the machine is in fault state
        /// </summary>
        /// <returns></returns>
        bool GetAxesFault();
        /// <summary>
        /// Creates report from vendor errors that could communicate with the machine
        /// </summary>
        /// <returns></returns>
        string ReportVendorSpecificError();
        /// <summary>
        /// Routine to move to relative using a <paramref name="distances"/> command
        /// </summary>
        /// <param name="distances"></param>
        void GroupMoveRelative(MoveRelativeCommand distances);
        /// <summary>
        /// Download Configuration to machine
        /// </summary>
        bool DownloadConfigurations();
        /// <summary>
        /// Trigger signal to enable High Votlage
        /// </summary>
        bool EnableHighVoltage();
        /// <summary>
        /// Performs a system validation and throws an exception in the case of an error
        /// </summary>
        void CheckSystem();
        /// <summary>
        /// Connects program with product
        /// </summary>
        void Connect();
        /// <summary>
        /// Disconnect program from product
        /// </summary>
        void Disconnect();
        /// <summary>
        /// Home all main access from the product
        /// JJF -- Rename to Home()
        /// </summary>
        bool HomeAll();
        /// <summary>
        /// Disable all axes from product
        /// </summary>
        void DisableAll();
        /// <summary>
        /// Routine to initialize the machine
        /// JJF -- Rename to initialize()
        /// </summary>
        void PrepareMachine();
        /// <summary>
        /// Enable all axis from the product
        /// JJF -- rename to enable()
        /// </summary>
        void EnableAll();
        /// <summary>
        /// Reset Product Axes
        /// JJF -- Needs some work before moving to base
        /// </summary>
        void ResetAxes();
        /// <summary>
        /// Abort All axis routine, first stop later disable
        /// </summary>
        void AbortAll();
        /// <summary>
        /// Stop all axis without disabling
        /// </summary>
        void StopAll();
        /// <summary>
        /// Load the default home positions
        /// </summary>
        void SetHomePositions();  // TODO: Moving into homeAll and refactor.
        /// <summary>
        /// Routine to move to a point
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="z"></param>
        /// <param name="safeZFirst"></param>
        void MoveToPoint(double x, double y, double z, bool safeZFirst = false);

        /// <summary>
        /// Returns true if one axis is in error state
        /// </summary>
        /// <returns></returns>
        bool CheckAxesErrors(); // JJF -- Difference between Checksystem??? Can we get rid of this later? Works as a property as well: HasAxisError
        /// <summary>
        /// Recover printer
        /// </summary>
        void Recover();
        /// <summary>
        /// Reset the latched axes error flag
        /// </summary>
        void ResetLatchedErrors();

        List<ReportItem> GetSnapshot();
        void LogSnapshot(List<ReportItem> reportItems);

    }
}
