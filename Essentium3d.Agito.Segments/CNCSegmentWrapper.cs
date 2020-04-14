using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
namespace Essentium3d.Agito.Segments
{
    public class CNCSegmentWrapper
    {
        public SegmentType SegmentType { get; set; }
        public int EncryptedType { get; set; }
        public List<CNCAxisId> InvolvedAxes { get; set; }
        public List<int> Parameters { get; set; }
        public int Speed { get; set; }
        public int EndSpeed { get; set; }
        public int[] TargetPositions { get; set; }
        public int[] InitialPositions { get; set; }
        public int[] Centers { get; set; }
        public ArcDirection ArcDirection { get; }
        public int AdditionalCycles { get; set; }
        public int Delay { get; set; }

        public CNCSegmentWrapper(SegmentType segmentType)
        {
            SegmentType = segmentType;
            AdditionalCycles = 0;
        }
    }
}
