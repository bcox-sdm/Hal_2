using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Interfaces
{
    public interface IWorkflowFlags
    {
        // Controller Flags

        /// <summary>
        /// True if the high voltage is enabled (all safety stuff is satisfied and the power relay is closed)
        /// </summary>
        bool IsHVEnabled         { get; }

        /// <summary>
        /// Returns true if all axes for all controllers are commutated
        /// </summary>
        bool IsCommutated { get; }

        /// <summary>
        /// Returns true if all axes for all controllers are enabled
        /// </summary>
        bool IsEnabled { get; }

        /// <summary>
        /// Returns true if all axes for all controllers are homed
        /// </summary>
        bool IsHomed { get; }

        bool IsPrintDisconnected {get  ; set;}

        // Workflow Flags

        /// <summary>
        /// True means the device has been configured, False otherwise
        /// </summary>
        bool IsControlConfigured {get  ; set;}

        //bool IsCalibrated        {get  ; set;}
        //bool IsPaused            {get  ; set;}
        //bool IsPreHeated         {get  ; set;}
        //bool IsPrintAborted      {get  ; set;}
        //bool IsPrintDone         {get  ; set;}

        /// <summary>
        /// True if the agito has lost power since the last app startup, false otherwise
        /// </summary>
        bool IsPowerFail           { get; }

    }
}
