using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Corner;
using Essentium3D.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Segments.GnodeToSegments.Segment
{
    public class T6SetCornerParams : IConverter
    {
        private CornerType _Type; 
        private int _RadiusMethod;
        private int _RadiusOrError;
        private int _AxisAccel;
        private int _MinimalAngleForCorner;
        private int _AxisAccelLimitType;
        public T6SetCornerParams(CornerType type, int radiusMethod, int radiusOrError, int axisAccel, int minimalAngleForCorner, int axisAccelLimitType)
        {
            _Type =type;
            _RadiusMethod= radiusMethod;
            _RadiusOrError= radiusOrError;
            _AxisAccel= axisAccel;
            _MinimalAngleForCorner= minimalAngleForCorner;
            _AxisAccelLimitType= axisAccelLimitType;
        }
        public CNCSegment GetSegment()
        {
            return CNCSegmentTypes.Get_T6_SetCornerParameter(_Type, (RadiusMethod)_RadiusMethod, (RadiusOrError)_RadiusOrError, _AxisAccel, _MinimalAngleForCorner, (AxisAccelerationLimitType)_AxisAccelLimitType);
        }
    }
}
