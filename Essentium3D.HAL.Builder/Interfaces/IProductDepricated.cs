using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using System.Threading;
using Essentium3D.Agito.Core;
using MathNet.Numerics.LinearAlgebra;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IProductDepricated
    {
        /// <summary>
        /// Contains the product parameters
        /// </summary>
        ProductParametersType ProductParameters { get; set; } // Alexi no HMI or SM ref but wont build, see why.
        /// <summary>
        /// Contains the machine parameters
        /// </summary>
        MachineParametersType MachineParameters { get; set; }

        /// <summary>
        /// Contains the BedFind parameters
        /// </summary>
        BedFindParametersType BedFindParameters { get; set; }

        // -------------------------------------------
        // JJF -- AMC style needs to go away? 

        /// <summary>
        /// Stores the default distance to move on a relative motion of X and Y
        /// JJF -- obsolete? work to depricate
        /// </summary>
        double XYDistance { get; set; }
        /// <summary>
        /// Stores the default distance to move on a relative motion of Z
        /// JJF -- obsolete? work to depricate
        /// 
        /// </summary>
        double ZDistance { get; set; }
        /// <summary>
        /// Stores the default distance to move on a relative motion of E
        /// 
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

        // -----------------------------------------
        // Extension Methods? 

        ///// <summary>
        ///// Create extension method helpers rather than forcing interface. 
        ///// </summary>
        //public static bool IsMoving(this IProductBase product)
        //{
        //    return Toolheads.Any.Axis.Ismoving();
        //}

        /// <summary>
        /// Is the printer paused during a print
        /// </summary>
        bool IsPrintPaused { get; set; }
        /// <summary>
        /// Returns true if any of the axis is in motion
        /// </summary>
        bool IsMoving { get; }
        /// <summary>
        /// Returns true if any of the axis is homing
        /// </summary>
        bool IsHoming { get; }
        /// <summary>
        /// Returns true if the controller is in CNC mode
        /// </summary>
        bool IsPrinting { get; }
        /// <summary>
        /// Returns true if all controllers are connected
        /// </summary>
        bool IsConnected { get; }
        /// <summary>
        /// Returns true if printer aborted and not recovered
        /// </summary>
        bool IsAborted { get; }

        // Considering making a generalized object that looks at the Mcode argument and does something??
        bool MCodeBedRequest { get; set; }
        int MCodeBedSetpoint { get; }
        bool MCodeIR1Request { get; set; }
        int MCodeIR1Setpoint { get; }
        bool MCodeIR2Request { get; set; }
        int MCodeIR2Setpoint { get; }
        bool MCodeFFRequest { get; set; }
        int MCodeFFSetpoint { get; }
        int MCodeFFPotSetpoint { get; }

        // ----------------------------------------------------------
        // Refactored Out

        /// <summary>
        /// Returns true if the machine is performing AutoBedLevel
        /// </summary>
        /// Alexi, Generalize to isRoutineActive, Or is cal active, is touch active, is abl active, is homing...
        /// Once we make isRoutineActive we will depricate
        bool IsABLActive { get; }
        /// <summary>
        /// Returns true if the touch routine is active
        /// </summary>
        bool IsTouchActive { get; }
        /// <summary>
        /// Returns true if the calibration sensor touch routine is active
        /// </summary>
        bool IsCalibrationTouchActive { get; }

        // ---------------------------------------------------------

        /// <summary>
        /// Returns true if the specified axis is moving
        /// </summary>
        /// <param name="axisId"></param>
        /// <returns></returns>
        bool IsJogging(HSE_AxisID axisId);  // TODO: Removal 

        //TODO: REPLACE Jog method
        /// <summary>
        /// Jog Specific axis using the specified JogType
        /// NEED TO BE REPLACED SOON
        /// </summary>
        /// <param name="id"></param>
        /// <param name="jogType"></param>
        /// <param name="direction"></param>
        void Jog(HSE_AxisID id, JogType jogType, Directions direction);  // TODO: Refactor

        /// <summary>
        /// Set the temperature setpoint for the active heater
        /// </summary>
        /// <param name="temp"></param>
        void SetHeaterTemp(double temp);  // TODO: Refactor/Removal

        /// <summary>
        /// Halt all motion from the product
        /// </summary>
        void StopAll();

        /// <summary>
        /// Disable current active heater
        /// </summary>
        void DisableHeater();  // TODO: Removal/refactor
        /// <summary>
        /// Enable the current active heater
        /// </summary>
        void EnableHeater(); // TODO: Removal/refactor
        /// <summary>
        /// Set the standby temperature for the current active Heater
        /// </summary>
        /// <param name="temp"></param>
        void SetStandbyTemp(double temp); //Alexi, take this out not being used. 
    }
}