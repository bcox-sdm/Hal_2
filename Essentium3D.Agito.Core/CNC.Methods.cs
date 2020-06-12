using AAComm.Services;
using AAComm.Shared;
using Essentium3d.Agito.Segments;
using Essentium3D.Agito.Domain;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Agito.Core
{
    public partial class CNC
    {
        public void InitialPosition(List<CNCAxisId> involvedAxes, int[] initialPositions)
        {
            CNCSegment segment = CNCSegmentTypes.Get_T7_SetInitialPositions(involvedAxes, initialPositions);
            Push(segment);
        }
        public void Clear()
        {
            _messenger.SendMessage(new AACommMessage(OnCNCACLearIsCalled, string.Format("ACNCAClear"), MessageType.Regular));
        }

        public void Push(CNCSegment segment)
        {
            StringBuilder strSegments = new StringBuilder();
            strSegments.Append($"ACNCAPushType,{segment.EncryptedType};");
            foreach (int parameter in segment.Parameters)
            {
                strSegments.Append($"ACNCAPushParam,{parameter};");
            }
            Sending = true;
            _messenger.SendMessage(new AACommMessage(OnPushSegmentsIsCalled, strSegments.ToString(), MessageType.BulkMessage));
        }
        public void Push(List<CNCSegment> segments)
        {

            StringBuilder strSegments = new StringBuilder();
            foreach (CNCSegment segment in segments)
            {
                strSegments.Append($"ACNCAPushType,{segment.EncryptedType};");
                foreach (int parameter in segment.Parameters)
                {
                    strSegments.Append($"ACNCAPushParam,{parameter};");
                }
            }
            _messenger.SendMessage(new AACommMessage(OnPushSegmentsIsCalled, strSegments.ToString(), MessageType.BulkMessage));
        }
    }
}
