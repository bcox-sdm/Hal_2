using CommonNet6.Settings;
using Essentium3D.Agito.Domain;

namespace Essentium3D.Hse.Interfaces
{
    public interface IAgitoProduct
    {

        /// <summary>
        /// AgitoParameters
        /// </summary>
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
    }
}
