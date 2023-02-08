using Essentium3D.Hse.Models;
using Essentium3D.Hse.Settings;
using System.Collections.Generic;


// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 
namespace Essentium3D.Hse.Interfaces
{
    /// <summary>
    /// The absolute most basic/fundamental parameters common to all machines. 
    /// </summary>
    public interface IProductBase
    {
        /// <summary>
        /// Returns true if any of the axis is in motion
        /// </summary>
        bool IsMoving { get; }

        /// <summary>
        /// Returns true if any of the axis is homing
        /// </summary>
        bool IsHoming { get; }

        /// <summary>
        /// Returns true if all controllers are connected
        /// </summary>
        bool IsConnected { get; }

        /// <summary>
        /// Returns true if all axes for all controllers are enabled
        /// </summary>
        bool IsEnabled { get; }

        /// <summary>
        /// Returns true if all axes for all controllers are commutated
        /// </summary>
        bool IsCommutated { get; }

        /// <summary>
        /// Returns true if all axes for all controllers are homed
        /// </summary>
        bool IsHomed{ get; }

        /// <summary>
        /// Returns true if printer aborted and not recovered
        /// </summary>
        bool IsAborted { get; }

        /// <summary>
        /// Contains the initial CNC configuration that will be used to convert Gcode to Agito CNCSegments
        /// </summary>
        CncSettingsCommon CncSettings { get; set; }

        /// <summary>
        /// AgitoParameters
        /// </summary>
        AgitoSettings AgitoSettings { get; }

        /// <summary>
        /// UserParameters
        /// </summary>
        UserSettingsCommon UserSettings { get; set; }

        /// <summary>
        /// Contains all parameters related to bed control
        /// </summary>
        IBedSettings BedSettings { get; set; }

        /// <summary>
        /// Returns the index of the current active toolhead
        /// JJF -- do we need id and current tool head obj? Whats the difference between active and current? 
        /// </summary>
        int ActiveToolHeadId { get; set; }
        /// <summary>
        /// List that contains all the toolheads of the product
        /// </summary>
        List<IToolhead> ToolHeads { get; }
        /// <summary>
        /// Returns current activated ToolHead
        /// </summary>
        IToolhead CurrentToolHead { get; }
        /// <summary>
        /// Return the feedrate of the machine
        /// </summary>
        double Feedrate { get; }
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
        /// Get initial IPrinterImage to pass to IPrinterMethods
        /// for completion
        /// </summary>
        object GetStatus();
        /// <summary>
        /// Reset the latched axes error flag
        /// </summary>
        void ResetLatchedErrors();
    }
}
