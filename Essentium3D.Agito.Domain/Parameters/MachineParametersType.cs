using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain.Parameters
{
    /// <summary>
    /// This contains all the parameters that only Technical users modify. Parameters that change machine to machine from the same product.
    /// </summary>
    public class MachineParametersType
    {
        public double PhaseZ2 { get; set; }
        public double PhaseZ3 { get; set; }
        public double ZHomePosition { get; set; }
        public double ZMinLimit { get;  set; }
        public double ZMaxLimit { get;  set; }
        public double TouchFastSpeed { get; set; }
        public double TouchLowSpeed { get; set; }
        public double BedLevelingErrorLimit { get; set; }
        public double BedLevelingZSpeed { get; set; }
        public double BedLevelingXYSpeed { get; set; }
        public double BedLevelingZSafeDistance { get; set; }
        public double MaxZOffsetLimit { get; set; }
        public double MaxPhaseLimit { get; set; }
        public double TriggerDistance_T0 { get; set; }
        public double TriggerDistance_T1 { get; set; }
        public int ToolHeadSafeDistance { get; set; }
        public double FullBedMaxLimit_X0 { get; set; }
        public double FullBedMinLimit_X1 { get; set; }
    }
}
