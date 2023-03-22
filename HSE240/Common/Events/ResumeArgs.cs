using Common.GatedEvents;

namespace Common.Events
{
    public class ResumeArgs : BaseArgs, IDescribe
    {
        public bool DoubleScanCurrentLayerEnable;   // Resume option
        public bool DoubleScanNextLayerEnable;      // Resume option 
        public bool VacuumBackfill;                 // Resume option
        //public bool RecoatBeforeScanningEnable;     // Resume option
        //public bool LowerPlatformEnable;            // Resume option

        public enum ResumeType 
        { 
            Continue,                                               // Continue from where we left off, even if building
            Terminate                                               // Do anything required to reset hardware after a build has been paused.  Gate the Terminate Event until done in case user wants to terminate
        };

        public ResumeType Param;                                    // Specifies what type of resume this is

        //public ResumeArgs(ResumeType Param, bool RecoatBeforeScanningEnable, bool LowerPlatformEnable, bool DoubleScanCurrentLayerEnable, bool DoubleScanNextLayerEnable, bool VacuumBackfill)
        public ResumeArgs(ResumeType Param, bool DoubleScanCurrentLayerEnable, bool DoubleScanNextLayerEnable, bool VacuumBackfill)
        {
            this.Param = Param;
            this.DoubleScanCurrentLayerEnable = DoubleScanCurrentLayerEnable;
            this.DoubleScanNextLayerEnable = DoubleScanNextLayerEnable;
            this.VacuumBackfill = VacuumBackfill;
            //this.RecoatBeforeScanningEnable = RecoatBeforeScanningEnable;
            //this.LowerPlatformEnable = LowerPlatformEnable;
        }

        public string Describe(string Preface = "")
        {
            return Preface + "ResumeType: Param=" + Param + ", DoubleScanCurrentLayerEnable: " + DoubleScanCurrentLayerEnable + ", DoubleScanNextLayerEnable: " + DoubleScanNextLayerEnable + ", VacuumBackfill: " + VacuumBackfill; ;
        }
    }
}
