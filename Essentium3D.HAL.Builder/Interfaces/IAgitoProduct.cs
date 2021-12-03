using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Domain;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IAgitoProduct
    {
        /// <summary>
        /// Start the refresh rate of pulling parameters from the controllers
        /// </summary>
        /// <param name="refreshRate"></param>
        void StartRefreshData(int refreshRate = 0);  // TODO: Move to agitoIProduct

        /// <summary>
        /// Stops the refresh of pulling parameters from the controller
        /// </summary>
        void StopRefreshData();  // TODO: Move to agitoIProduct

        /// <summary>
        /// Returns String with the report of the print progress (In Agito Segments)
        /// </summary>
        /// <returns></returns>
        string ReportPrintProgress();

        AgitoParametersType AgitoParameters { get; }
        /// <summary>
        /// Returns string reporting the extruder registers needed to troubleshoot Essentium Function on Agito Controllers
        /// </summary>
        /// <param name="extruderId"></param>
        /// <returns></returns>
        string ReportExtruderRegisters(int extruderId = 0);
        /// <summary>
        /// Reset the programs running inside the controllers
        /// </summary>
        void ResetControllerPrograms();
        /// <summary>
        /// Connects to each of the axis on the product, if disconnected
        /// </summary>
        void ConnectAxes();
        /// <summary>
        /// Commutates using the specified method
        /// </summary>
        void CommutateMainAxes(ComtMode comtMode);
        /// <summary>
        /// Fills buffer at maximum. Returns true if there are missing Gcodes to send.
        /// </summary>
        /// <param name="initialLoadCount">Number of segments to initially load before exiting to allow print to start</param>
        bool FillBuffer(int initialLoadCount = 0);  // TODO: Move to AgitoIproduct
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
        GridProbeResult GridProbe((double, double, double) startCord, (double, double) increments, (int, int) nxn, int nSamples = 1, double minZ = -1, int toolHead = -1,
            bool dumpToCsv = false, string filenamePrefix = "", bool inPlanarization = false);  // TODO: Removal/refactor
        double TriggerDistanceCalibration(int toolHead = -1);
        /// <summary>
        /// Save the print state
        /// </summary>
        void PushPrintState(); // TODO: Move to AgitoIProduct
    }
}
