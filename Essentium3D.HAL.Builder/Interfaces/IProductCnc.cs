using Essentium3D.Agito.Domain;

namespace Essentium3D.HAL.Builder.Interfaces
{
    /// <summary>
    /// JJF -- Potentially move to own class later.
    /// </summary>
    public interface IProductCnc
    {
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
        /// <summary>
        /// Returns String with the report of the print progress (In Agito Segments)
        /// </summary>
        /// <returns></returns>
        string ReportPrintProgress();
    }
}