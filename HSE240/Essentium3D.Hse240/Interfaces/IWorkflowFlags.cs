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
        //bool IsHVEnabled         {get  ; set;}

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
        //bool IsPowerFail         {get; set; }

    }
}
