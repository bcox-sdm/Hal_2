using CommonNet6.Settings;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Models;
using System.Collections.Generic;
using static Essentium3D.Hse.Models.HseBase;

namespace Essentium3D.Hse.Interfaces.Cnc
{
    /// <summary>
    /// JJF -- Potentially move to own class later.
    /// </summary>
    public interface ICnc
    {


        Dictionary<string, ICode> Codes { get; set; }
        Dictionary<int, McodeBase> PeripheralMCode { get; set; } 

        /// <summary>
        /// Return the feedrate of the machine
        /// </summary>
        double Feedrate { get; }
        ICncStatus CNCStatus { get; }
        /// <summary>
        /// Contains the initial CNC configuration that will be used to convert Gcode to Agito CNCSegments
        /// </summary>
        CncSettingsCommon CncSettings { get; set; }
        /// <summary>
        /// Returns true if CNC is running
        /// </summary>
        bool IsCnCRunning { get; }
        /// <summary>
        /// Is the printer paused during a print
        /// </summary>
        bool IsPaused { get; set; }
        /// <summary>
        /// Enables or disables the step mode on the CNC
        /// </summary>
        bool StepMode { get; set; }
        /// <summary>
        ///  Used by the user to scale the CNC speed (and acceleration/deceleration) along the CNC path.
        ///  By affecting the speed and acceleration/deceleration, the feedrate override actually affects the duration of time that will be needed to perform the CNC motion.
        /// A value of 100 (%) means that the motion will be according to the values defined in the CNC FIFO segments.
        /// A value of 50 (%), for example, means that the CNC will be performed at twice the time that was needed to perform the nominal CNC motion as defined in the CNC FIFO.
        /// </summary>
        int FeedrateOverride { get; set; }

        string ConfigFilePath { get; }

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
        /// Handles closing gcode streamer
        /// </summary>
        void CloseGCodeStream();
        /// <summary>
        /// Returns String with the report of the print progress (In Agito Segments)
        /// </summary>
        /// <returns></returns>
        string ReportPrintProgress();
        /// <summary>
        /// Fills buffer at maximum. Returns true if there are missing Gcodes to send.
        /// </summary>
        /// <param name="initialLoadCount">Number of segments to initially load before exiting to allow print to start</param>
        bool FillBuffer(int initialLoadCount = 0);
        /// <summary>
        /// Save the print state
        /// </summary>
        void PushPrintState();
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
        void ResumeCNC();
        /// <summary>
        /// Executes a single buffered command on CNC motion
        /// </summary>
        void DoStepCNC();
        List<int> GetInvolvedToolheadsOnGcode(string gcode);

    }
}