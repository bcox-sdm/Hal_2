using Essentium3D.Agito.Domain;
using System.Collections.Generic;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using System.Threading;
using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Domain;
using MathNet.Numerics.LinearAlgebra;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IProduct
    {
        #region Parameters

        /// <summary>
        /// Contains the product parameters
        /// </summary>
        ProductParametersType ProductParameters { get; set; }
        /// <summary>
        /// Contains the machine parameters
        /// </summary>
        MachineParametersType MachineParameters { get; set; }
        /// <summary>
        /// Contains the User parameters
        /// </summary>
        UserParametersType UserParameters { get; set; }
        /// <summary>
        /// Contains the Calibration parameters
        /// </summary>
        CalibrationParametersType CalibrationParameters { get; set; }
        /// <summary>
        /// Contains the BedFind parameters
        /// </summary>
        BedFindParametersType BedFindParameters { get; set; }
        #endregion

        #region User Properties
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
        /// Stores the File Directory that will be used to construct the File Path together with FileName
        /// </summary>
        string FileDirectory { get; set; }
        /// <summary>
        /// Stores the File name that will be used to construct to File Path together with FileDirectory
        /// </summary>
        string FileName { get; set; }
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
        /// <summary>
        /// Stores the default distance that is used in Z to move before motions of X and Y
        /// </summary>
        double SafeZDistance { get; set; }
        /// <summary>
        /// Stores the current ID of the Active Tool Head
        /// </summary>
        #endregion


        #region Status Properties
        /// <summary>
        /// Contatins all the status variables used for HMI
        /// </summary>
        IStatusHandler StatusHandler { get; set; }

        /// <summary>
        /// Manages all events and errors of the HAL layer and below
        /// </summary>
        IHAL_EventHandler HAL_EventHandler { get; set; }

        /// <summary>
        /// Returns the index of the current active toolhead
        /// </summary>
        int ActiveToolHeadId { get; set; }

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
        /// Returns true if the homing procedure was succesful
        /// </summary>
        bool IsHomeSuccessful { get; }
        /// <summary>
        /// Returns true if all controllers are connected
        /// </summary>
        bool IsConnected { get; }
        /// <summary>
        /// Returns true if the Z axes are synchronized
        /// </summary>
        bool IsSynchronized { get; }
        /// <summary>
        /// Returns true if printer aborted and not recovered
        /// </summary>
        bool IsAborted { get; }
        /// <summary>
        /// Return the feedrate of the machine
        /// </summary>
        double Feedrate { get; }

        /// <summary>
        /// Returns true if the machine is performing AutoBedLevel
        /// </summary>
        bool IsABLActive { get; }

        /// <summary>
        /// Returns true if the touch routine is active
        /// </summary>
        bool IsTouchActive { get; }

        /// <summary>
        /// Returns true if the calibration sensor touch routine is active
        /// </summary>
        bool IsCalibrationTouchActive { get; }

        /// <summary>
        /// Get the current percentage progress through a print
        /// </summary>
        double PrintProgress { get; }

        /// <summary>
        /// Returns Main Data Logging File (For HSE_280i this only returns Controller101)
        /// </summary>
        string DataLoggingFileName { get; }

        /// <summary>
        /// Returns true if logger is enabled
        /// </summary>
        LoggerState LoggerStatus { get; }
        #endregion

        /// <summary>
        /// List that contains all the toolheads of the product
        /// </summary>
        List<IToolHeadHSE> ToolHeads { get; }

        /// <summary>
        /// Returns current activated ToolHead
        /// </summary>
        IToolHeadHSE CurrentToolHead { get; }


        #region Peripherals
        /// <summary>
        /// Sensor used to calibrate X,Y,Z Toolhead offset
        /// </summary>
        IDigitalInput CalibrationSensor { get; }

        /// <summary>
        /// Controls the Build Volume Lights
        /// </summary>
        IDigitalOutput BuildVolumeLights1 { get; set; }

        /// <summary>
        /// Controls the Build Volume Lights
        /// </summary>
        IDigitalOutput BuildVolumeLights2 { get; set; }

        /// <summary>
        /// Controls the Vacuum Bed Pump
        /// </summary>
        IDigitalOutput VacuumBed { get; set; }

        /// <summary>
        /// Sensor for pressure issues
        /// </summary>
        IDigitalInput PressureAlarm { get; }

        bool MCodeBedRequest { get; set; }
        int MCodeBedSetpoint { get; }

        bool MCodeIR1Request { get; set; }
        int MCodeIR1Setpoint { get; }

        bool MCodeIR2Request { get; set; }
        int MCodeIR2Setpoint { get; }

        bool MCodeFFRequest { get; set; }
        int MCodeFFSetpoint { get; }
        #endregion

        /// <summary>
        /// Performs a system validation and throws an exception in the case of an error
        /// </summary>
        void CheckSystem();
        /// <summary>
        /// Returns true if the specified axis is moving
        /// </summary>
        /// <param name="axisId"></param>
        /// <returns></returns>
        bool IsJogging(HSE_AxisID axisId);
        /// <summary>
        /// Start the refresh rate of pulling parameters from the controllers
        /// </summary>
        /// <param name="refreshRate"></param>
        void StartRefreshData(int refreshRate = 0);

        /// <summary>
        /// Stops the refresh of pulling parameters from the controller
        /// </summary>
        void StopRefreshData();
        /// <summary>
        /// Connects program with product
        /// </summary>
        void Connect();
        /// <summary>
        /// Disconnect program from product
        /// </summary>
        void Disconnect();
        /// <summary>
        /// Halt all motion from the product
        /// </summary>
        void Halt();
        /// <summary>
        /// Home all main access from the product
        /// </summary>
        bool HomeAll();
        //TODO: REPLACE Jog method
        /// <summary>
        /// Jog Specific axis using the specified JogType
        /// NEED TO BE REPLACED SOON
        /// </summary>
        /// <param name="id"></param>
        /// <param name="jogType"></param>
        /// <param name="direction"></param>
        void Jog(HSE_AxisID id, JogType jogType, Directions direction);
        /// <summary>
        /// Disable all axes from product
        /// </summary>
        void DisableAll();
        /// <summary>
        /// Execute Park routine using the specified park position
        /// </summary>
        void Park(ParkOptions parkOptions = ParkOptions.Purge, bool retractExtruder = false);

        /// <summary>
        /// Routine to initialize the machine
        /// </summary>
        void PrepareMachine();
        /// <summary>
        /// Set Z limits based on if in print.
        /// </summary>
        void SetZLimits(bool inPrint = false);
        /// <summary>
        /// Load the default home positions
        /// </summary>
        void SetHomePositions();
        /// <summary>
        /// Set the temperature setpoint for the active heater
        /// </summary>
        /// <param name="temp"></param>
        void SetHeaterTemp(double temp);
        /// <summary>
        /// Enable all axis from the product
        /// </summary>
        void EnableAll();
        /// <summary>
        /// Routine to move to a point
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="z"></param>
        /// <param name="safeZFirst"></param>
        void MoveToPoint(double x, double y, double z, bool safeZFirst = false);

        /// <summary>
        /// Stop the specified Axis
        /// </summary>
        /// <param name="axisId"></param>
        void StopAxis(HSE_AxisID axisId);
        /// <summary>
        /// Starts the rough touch Routine
        /// </summary>
        void ZHomeRoughTouch();
        /// <summary>
        /// Starts Auto Bed Level Routine  DEPRECATED
        /// </summary>
        void StartABL();
        /// <summary>
        /// Starts Auto Bed Level Routine
        /// </summary>
        void AutoBedLevel(bool runOnce = false);
        /// <summary>
        /// Enables or disables topo
        /// </summary>
        TopoState TopoEnable { get; set;}
        /// <summary>
        /// Read/Writes regitister for user Z offset, such as thicker/thinner. 
        /// </summary>
        double UserZOffset { get; set; }
        /// <summary>
        /// Read/Write active head to GenData[]
        /// </summary>
        int activeHead_CNC { get; set; }
        /// <summary>
        /// Set the topo disipation distance.
        /// </summary>
        double TopoDisipationDistance { get; set; }
        /// <summary>
        /// Starts Bed Mapping Routine in grid based on config file. DEPRECATED
        /// </summary>
        void BedMapping(int toolHead = 0);
        /// <summary>
        /// Starts Bed Mapping Routine in grid based on config file. DEPRECATED
        /// </summary>
        void BedMappingWithABL(int toolHead = 0, bool shortZStart = false, bool skipABLandDataTrans = false);
        /// <summary>
        /// Aborts ABL and Offset Calibration Routines
        /// </summary>
        void AbortCalibrationRoutine();
        /// <summary>
        /// Enable Synchronized Axes
        /// </summary>
        void SyncAxes_Enable();
        /// <summary>
        /// Disable Synchronized Axes
        /// </summary>
        void SyncAxes_Disable();
        /// <summary>
        /// Reset Product Axes
        /// </summary>
        void ResetAxes();
        /// <summary>
        /// Home Synchronizaed Axes
        /// </summary>
        void SyncAxes_Home();
        /// <summary>
        /// Abort Synchronizaed Axes
        /// </summary>
        void SyncAxes_Abort();
        /// <summary>
        /// Returns true if one axis is in error state
        /// </summary>
        /// <returns></returns>
        bool CheckAxesErrors();
        /// <summary>
        /// Reset Synchronized Axes
        /// </summary>
        void SyncAxes_Reset();
        /// <summary>
        /// Set Offsets for Synchronized Axes
        /// </summary>
        /// <param name="z2Offset"></param>
        /// <param name="z3Offset"></param>
        void SyncAxes_SetOffsets(double z2Offset, double z3Offset);
        /// <summary>
        /// Set the standby temperature for the current active Heater
        /// </summary>
        /// <param name="temp"></param>
        void SetStandbyTemp(double temp);
        /// <summary>
        /// Disable current active heater
        /// </summary>
        void DisableHeater();
        /// <summary>
        /// Returns the heater temp of the specified toolhead
        /// </summary>
        /// <param name="toolHead"></param>
        /// <returns></returns>
        double GetHeaterTemp(int toolHead);
        /// <summary>
        /// Enable the current active heater
        /// </summary>
        void EnableHeater();
        /// <summary>
        /// Routine to move to relative using a <paramref name="distances"/> command
        /// </summary>
        /// <param name="distances"></param>
        void MoveRelative(MoveRelativeCommand distances);
        /// <summary>
        /// Abort All axis routine, first stop later disable
        /// </summary>
        void AbortAll();
        /// <summary>
        /// Stop all axis without disabling
        /// </summary>
        void StopAll();

        /// <summary>
        /// Connects to each of the axis on the product, if disconnected
        /// </summary>
        void ConnectAxes();

        /// <summary>
        /// Commutates using the specified method
        /// </summary>
        void CommutateMainAxes(ComtMode comtMode);


        /// <summary>
        /// Initialize Touch Routine
        /// </summary>
        /// <param name="mre"></param>
        void StartTouchRoutine(int toolHead = -1);
        /// <summary>
        /// Initialize Touch Routine for calibration sensor
        /// </summary>
        /// <param name="mre"></param>
        void StartCalibrationTouchRoutine();
        /// <summary>
        /// Reset the latched axes error flag
        /// </summary>
        void ResetLatchedErrors();
        /// <summary>
        /// Returns heater setpoint of the specified toolhead
        /// </summary>
        /// <param name="v"></param>
        /// <returns></returns>
        double GetHeaterSetPoint(int toolHead);
        /// <summary>
        /// Get initial IPrinterImage to pass to IPrinterMethods
        /// for completion
        /// </summary>
        object GetStatus();
        /// <summary>
        /// Recover agito printer
        /// </summary>
        void RecoverMachine();
        /// <summary>
        /// Fills buffer at maximum. Returns true if there are missing Gcodes to send.
        /// </summary>
        /// <param name="initialLoadCount">Number of segments to initially load before exiting to allow print to start</param>
        bool FillBuffer(int initialLoadCount = 0);

        /// <summary>
        /// Returns the last sample value from the active toolhead
        /// </summary>
        /// <returns></returns>
        double GetTouchSample(int toolHead = -1);

        /// <summary>
        /// Returns the last sample value from the calibration sensor
        /// </summary>
        /// <returns></returns>
        double GetCalibrationTouchSample();

        /// <summary>
        /// Returns the source of the last calibration probe (t0abl, t1abl, cal button, etc.)
        /// </summary>
        /// <returns>Enum type of which probe was touched</returns>
        TriggerSourceType GetCalibrationTouchSource();

        /// <summary>
        /// Apply the Z Offsets to the all the Z axes
        /// </summary>
        /// <param name="z_offsets"></param>
        void ApplyZOffsets(double[] z_offsets);

        /// <summary>
        /// Probe space in a n*
        /// </summary>
        /// <param name="startCord">Initial coordinates for probe</param>
        /// <param name="increments">Tuple for x and y increment distance</param>
        /// <param name="nxn">Tuple for the number of probes in x and y</param>
        /// <param name="nSamples">integer for how many sample probes to take at each location and average</param>
        /// <param name="minZ">distance to end probe and return min height</param>
        /// <param name="toolHead">toolhead to perform probe on</param>
        /// <param name="dumpToCsv">if specified, a csv will be output to the LoggingData folder with the formatted data</param>
        /// <param name="filenamePrefix">a string which will be prepended to csv filename</param>
        /// <returns>Returns GridProbeResult containing matrix and list of sampled points</returns>
        GridProbeResult GridProbe((double, double, double) startCord,
            (double, double) increments, (int, int) nxn, int nSamples = 1, double minZ = -1, int toolHead = -1,
            bool dumpToCsv = false, string filenamePrefix = "", bool inPlanarization = false);

        (double, double, double) ToolHeadAutoCalibration(int toolHead = -1);

        (double, double, double) ToolHeadSmallAutoCalibration(int toolHead = -1);

        double TriggerDistanceCalibration(int toolHead = -1);

        (double, double, double) ToolHeadAutoCalibration((double, double, double) startCord,
            (double, double) increments, (int, int) nxn, double refTemp, double minZ = -1, int toolHead = -1);

        (double, double, double) ToolHeadSmallAutoCalibration((double, double, double) startCord,
            (double, double) increments, (int, int) nxn, double refTemp, double minZ = -1, int toolHead = -1);

        double TriggerDistanceCalibration((double, double, double) startCord, double minZ = -1, int toolHead = -1);


        /// <summary>
        /// Auto-calibrate both heads.
        /// Long blocking method, use a task and monitor progress
        /// </summary>
        /// <returns></returns>
        (double, double, double) OffsetsAutoCalibrationRoutine();

        /// <summary>
        /// Start Logging Data
        /// </summary>
        void StartDataBack();

        /// <summary>
        /// Stop Logging Data
        /// </summary>
        void StopDataBack();

        /// <summary>
        /// Open Loggind Data File
        /// </summary>
        void OpenDataBack();

        /// <summary>
        /// Close the Relay for the Safety Hozzle
        /// </summary>
        void CloseSafetyRelay();

        /// <summary>
        /// Open the Relay for the Safety Hozzle
        /// </summary>
        void OpenSafetyRelay();


        #region CNC Commands

        /// <summary>
        /// Enables or disables the step mode on the CNC
        /// </summary>
        ON_OFF StepMode { get; set; }

        /// <summary>
        ///  Used by the user to scale the CNC speed (and acceleration/deceleration) along the CNC path.
        ///  By affecting the speed and acceleration/deceleration, the feedrate override actually affects the duration of time that will be needed to perform the CNC motion.
        /// A value of 100 (%) means that the motion will be according to the values defined in the CNC FIFO segments.
        /// A value of 50 (%), for example, means that the CNC will be performed at twice the time that was needed to perform the nominal CNC motion as defined in the CNC FIFO.
        /// </summary>
        int FeedrateOverride { get; set; }

        /// <summary>
        /// Returns the Free space on the CNC buffer
        /// </summary>
        int CNCFreeSpace { get; }
        /// <summary>
        /// Starts the printing from CNC
        /// </summary>
        void StartCNC();

        /// <summary>
        /// Starts the printing from CNC at last segment or segment specified
        /// </summary>
        void RestartCNC();

        /// <summary>
        /// Stops CNC motion at the end of current motion.
        /// </summary>
        void StopCNC();

        /// <summary>
        /// Abort CNC member axis to immediately stop cnc system
        /// </summary>
        void AbortCNC();

        /// <summary>
        /// Decrease speed to 0 along the trajectory of the CNC motion
        /// </summary>
        void PauseCNC();

        /// <summary>
        /// Resumes paused CNC motion
        /// </summary>
        void UnPauseCNC();

        /// <summary>
        /// Executes a single buffered command on CNC motion
        /// </summary>
        void DoStepCNC();
        /*
        /// <summary>
        /// Returns a string with the cause of the axis error
        /// </summary>
        /// <returns></returns>
        string ReportAxisError();
        */

        /// <summary>
        /// Returns String with the report of the print progress (In Agito Segments)
        /// </summary>
        /// <returns></returns>
        string ReportPrintProgress();

        /// <summary>
        /// Is the printer paused during a print
        /// </summary>
        bool IsPrintPaused { get; set; }

        /// <summary>
        /// Save the print state
        /// </summary>
        void PushPrintState();

        /// <summary>
        /// Return the printer to the saved print state
        /// This will move axes
        /// </summary>
        void PopPrintState();

        /// <summary>
        /// Returns if hozzle is at the setpoint temperature
        /// </summary>
        /// <param name="PercentThreshold">0-100 percent hysteresis on temperature check</param>
        /// <param name="toolhead">toolhead id, -1 for current</param>
        /// <param name="waitCheckCooldown">specifies if true to return false until temperature is in range of setpoint</param>
        /// <returns></returns>
        bool IsHeaterAtTemp(double PercentThreshold = 5, int toolhead = -1, bool waitCheckCooldown = false);
        #endregion
    }
}
