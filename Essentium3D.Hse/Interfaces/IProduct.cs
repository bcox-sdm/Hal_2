using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Models;
using System;
using System.Collections.Generic;
using System.Threading;

// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 
namespace Essentium3D.Hse.Interfaces
{
    /// <summary>
    /// Higher-level parameters of each machine. Still common to all machines. 
    /// </summary>
    public interface IProduct : IProductBase, IMachineStatus // JJF -- Change IMachineStatus from is a to has a in IProduct[Extended]
    {
        /// <summary>
        /// Returns dictionary of devices and versions
        /// </summary>
        /// <returns></returns>
        Dictionary<string, Version> GetVersions();

        string ConfigFilePath { get; }

        /// <summary>
        /// BedMapResultsType
        /// </summary>
        IBedMapResultSettings BedMapResults { get; set; }

        /// <summary>
        /// BedMappingParametersType
        /// </summary>
        IBedMapSettings BedMapSettings { get; set; }

        /// <summary>
        /// Stores the File Directory that will be used to construct the File Path together with FileName
        /// </summary>
        string FileDirectory { get; set; }
        /// <summary>
        /// Stores the File name that will be used to construct to File Path together with FileDirectory
        /// </summary>
        string FileName { get; set; }
        /// <summary>
        /// Get the current percentage progress through a print
        /// </summary>
        double PrintProgress { get; }

        long PrintTotalLines { get; }
        long PrintCurrentLine { get; }
        /// <summary>
        /// Enables or disables topo
        /// </summary>
        TopoState TopoEnable { get; set; }
        /// <summary>
        /// Read/Writes regitister for user Z offset, such as thicker/thinner. 
        /// </summary>
        double DynamicZOffset { get; set; }
        /// <summary>
        /// Set the topo disipation distance.
        /// </summary>
        double TopoDisipationDistance { get; set; }
        /// <summary>
        /// Execute Park routine using the specified park position
        /// </summary>
        void Park(ParkOptions parkOptions = ParkOptions.Purge, bool retractExtruder = false);
        /// <summary>
        /// Starts Bed Mapping Routine in grid based on config file. DEPRECATED
        /// </summary>
        void BedMapping(int toolHead , double? CalibrationTemp, double? StandByTemp, CancellationToken canToken);
        /// <summary>
        /// Aborts ABL and Offset Calibration Routines
        /// </summary>
        void AbortCalibrationRoutine();
        /// <summary>
        /// Starts the rough touch Routine
        /// </summary>
        void BedHomeRoughTouch(double? CalibrationTemp, double? StandByTemp, CancellationToken canToken);  // Not currently in any HMI for this branch but is in the 240
        /// <summary>
        /// Close the Relay for the Safety Hozzle
        /// </summary>
        void CloseSafetyRelay();  // TODO: Removal/Refactor turn into a direct toolhead call include the 100 ms wait.
        /// <summary>
        /// Open the Relay for the Safety Hozzle
        /// </summary>
        void OpenSafetyRelay();  // TODO: Removal/Refactor turn into a direct toolhead call include the 100 ms wait.
        /// <summary>
        /// Routine to move to relative using a <paramref name="distances"/> command
        /// </summary>
        /// <param name="distances"></param>
        void GroupMoveRelative(MoveRelativeCommand distances);
        
        bool IsPrinting { get; }
    }
}
