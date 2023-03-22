using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Settings;

namespace Essentium3D.Hse.Interfaces
{
    public interface IAgitoProduct
    {

        /// <summary>
        /// Returns String with the report of the print progress (In Agito Segments)
        /// </summary>
        /// <returns></returns>
        string ReportPrintProgress();

        AgitoSettings AgitoSettings { get; }
        /// <summary>
        /// Returns string reporting the extruder registers needed to troubleshoot Essentium Function on Agito Controllers
        /// </summary>
        /// <param name="extruderId"></param>
        /// <returns></returns>
        string ReportExtruderRegisters(int extruderId = 0);
        /// <summary>
        /// Reset the programs running inside the controllers
        /// </summary>
        bool ResetControllerPrograms();
        /// <summary>
        /// Connects to each of the axis on the product, if disconnected
        /// </summary>
        void ConnectAxes();
        /// <summary>
        /// Commutates using the specified method
        /// </summary>
        bool CommutateMainAxes(ComtMode comtMode);
        /// <summary>
        /// Fills buffer at maximum. Returns true if there are missing Gcodes to send.
        /// </summary>
        /// <param name="initialLoadCount">Number of segments to initially load before exiting to allow print to start</param>
        bool FillBuffer(int initialLoadCount = 0);  

        /// <summary>
        /// Save the print state
        /// </summary>
        void PushPrintState(); 
    }
}
