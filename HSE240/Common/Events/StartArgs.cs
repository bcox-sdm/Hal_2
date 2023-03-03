using Common.GatedEvents;

namespace Common.Events
{
    public class StartArgs : BaseArgs, IDescribe
    {
        public string JobId;                        // JobId to start
        public int StartingLayer;                   // Layer to start build on, 1 is first layer
        public bool DoubleScanCurrentLayerEnable;   // Pre-Start/Resume option
        public bool DoubleScanNextLayerEnable;      // Pre-Start/Resume option 
        public bool VacuumBackfill;                 // Pre-Start/Resume option
        public string BuildName;                    // Folder root name for logs, etc. for this build
        //public bool RecoatBeforeScanningEnable;     // Pre-Start/Resume option
        //public bool LowerPlatformEnable;            // Pre-Start/Resume option

        //public StartArgs(string JobId, int StartingLayer, bool RecoatBeforeScanningEnable, bool LowerPlatformEnable, bool DoubleScanCurrentLayerEnable, bool DoubleScanNextLayerEnable, bool VacuumBackfill)
        public StartArgs(string JobId, int StartingLayer, bool DoubleScanCurrentLayerEnable, bool DoubleScanNextLayerEnable, bool VacuumBackfill, string BuildName)
        {
            this.JobId = JobId;
            this.StartingLayer = StartingLayer;
            this.DoubleScanCurrentLayerEnable = DoubleScanCurrentLayerEnable;
            this.DoubleScanNextLayerEnable = DoubleScanNextLayerEnable;
            this.VacuumBackfill = VacuumBackfill;
            this.BuildName = BuildName;
            //this.RecoatBeforeScanningEnable = RecoatBeforeScanningEnable;
            //this.LowerPlatformEnable = LowerPlatformEnable;
        }

        public string Describe(string Preface = "")
        {
            //return Preface + "JobId: " + JobId + ", StartingLayer: " + StartingLayer + ", RecoatBeforeScanningEnable: " + RecoatBeforeScanningEnable + ", LowerPlatformEnable: " + LowerPlatformEnable + ", DoubleScanCurrentLayerEnable: " + DoubleScanCurrentLayerEnable + ", DoubleScanNextLayerEnable: " + DoubleScanNextLayerEnable + ", VacuumBackfill: " + VacuumBackfill;
            return Preface + "JobId: " + JobId + 
                             ", StartingLayer: " + StartingLayer + 
                             ", DoubleScanCurrentLayerEnable: " + DoubleScanCurrentLayerEnable + 
                             ", DoubleScanNextLayerEnable: " + DoubleScanNextLayerEnable + 
                             ", VacuumBackfill: " + VacuumBackfill + 
                             ", BuildFolder: " + BuildName;
        }
    }
}
