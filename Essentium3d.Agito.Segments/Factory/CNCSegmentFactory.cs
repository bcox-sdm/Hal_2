using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
namespace Essentium3d.Agito.Segments.Factory
{
    public sealed partial class CNCSegmentFactory
    {
        #region Singleton
        private static CNCSegmentFactory instance = null;
        private static object padlock = new object();
        CNCSegmentFactory()
        {

        }

        public static CNCSegmentFactory Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new CNCSegmentFactory();
                    }
                }
                return instance;
            }
        }
        #endregion

        public CNCSegment Create(CNCSegmentWrapper segmentWrapper)
        {
            switch (segmentWrapper.SegmentType)
            {
                case SegmentType.T1_LinearMotion:
                    return GetT1LinearMotion(segmentWrapper.InvolvedAxes, segmentWrapper.TargetPositions, segmentWrapper.Speed, segmentWrapper.EndSpeed);
                case SegmentType.T2_ArcMotion:
                    return GetT2ArcMotion(segmentWrapper.InvolvedAxes, segmentWrapper.TargetPositions, segmentWrapper.Centers, segmentWrapper.ArcDirection, segmentWrapper.Speed, segmentWrapper.EndSpeed, segmentWrapper.AdditionalCycles);
                case SegmentType.T3_HelixMotion:
                    return GetT3HelixMotion(segmentWrapper.InvolvedAxes, segmentWrapper.TargetPositions, segmentWrapper.Centers, segmentWrapper.ArcDirection, segmentWrapper.Speed, segmentWrapper.EndSpeed, segmentWrapper.AdditionalCycles);
                default:
                    return null;

            }
        }

    }
}
