// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface ISynchronizeBed 
    {
        //TODO: JM: Product dependancy
        SyncBedParametersType SyncBedParameters { get; set; }
        BedLevelPointsType BedLevelPoints { get; set; }

        ISyncAxesAlarms SyncAxesAlarms { get; }
        ISyncBedStatus SyncBedStatus { get; }
        /// <summary>
        /// Returns true if the Z axes are synchronized
        /// </summary>
        bool IsSynchronized { get; }
        /// <summary>
        /// Enable Synchronized Axes
        /// </summary>
        void SyncAxes_Enable();
        /// <summary>
        /// Disable Synchronized Axes
        /// </summary>
        void SyncAxes_Disable();
        /// <summary>
        /// Abort Synchronizaed Axes
        /// </summary>
        void SyncAxes_Abort();
        /// <summary>
        /// Reset Synchronized Axes
        /// </summary>
        void SyncAxes_Reset();
        /// <summary>
        /// Starts Auto Bed Level Routine
        /// </summary>
        void AutoBedLevel(bool runOnce = false);  // TODO: Rename to StartABL and get rid of orignal StartABL
        //TODO: JM: Ask Alexi, Commented to build
        /*
        /// <summary>
        /// Starts Bed Mapping Routine in grid based on config file. DEPRECATED
        /// JJF -- Not common to all FDM. Remove later
        /// </summary>
        void BedMappingWithABL(int toolHead = 0, bool shortZStart = false, bool skipABLandDataTrans = false); // Rename to Bedmapping and set skipABLandDataTrans to default as true 
        */
    }
}
