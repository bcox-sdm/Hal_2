using AAComm.Services;
using AAComm.Shared;
using Essentium.Converter.Agito;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Messaging;

namespace Essentium3D.Agito.Core
{
    public partial class CNC
    {
        public void InitialPosition(int[] parameters)
        {
            CNCASegment segment = CNCASegment.Get_T7_SetInitialPositions(InvolvedAxes.ABC, parameters);
            Push(segment);
        }
        public void Clear()
        {
            _messenger.SendMessage(OnCNCACLearIsCalled, string.Format("ACNCAClear"), MessageType.Regular);
        }
        private void CalculateFreeSpace()
        {
            _messenger.SendMessage(OnFreeSpaceIsCalled, "ACNCAStatus[7]");
        }

        public void Push(CNCASegment segment)
        {
            StringBuilder strSegments = new StringBuilder();
            strSegments.Append($"ACNCAPushType,{segment.EncriptedType};");
            foreach (int parameter in segment.Parameters)
            {
                strSegments.Append($"ACNCAPushParam,{parameter};");
            }
            Sending = true;
            _messenger.SendMessage(OnPushSegmentsIsCalled, strSegments.ToString(), MessageType.BulkMessage);
        }
        public void Push(List<CNCASegment> segments)
        {

            StringBuilder strSegments = new StringBuilder();
            foreach (CNCASegment segment in segments)
            {
                strSegments.Append($"ACNCAPushType,{segment.EncriptedType};");
                foreach (int parameter in segment.Parameters)
                {
                    strSegments.Append($"ACNCAPushParam,{parameter};");
                }
            }
            _messenger.SendMessage(OnPushSegmentsIsCalled, strSegments.ToString(), MessageType.BulkMessage);
        }
    }
}
