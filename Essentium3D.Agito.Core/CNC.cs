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
    public class CNC
    {
        private Messenger _messenger;
        private bool _stepMode;

        public CNC(Messenger messenger)
        {
            _messenger = messenger;
            _stepMode = true;
            FreeSpace = 1000;
            Task.Run(() =>
            {
                //GetFreeSpace();
                
            });

        }

        public bool Sending { get; private set; }

        public int FreeSpace { get; private set; }
        public bool StepMode
        {
            get
            {
                return _stepMode;
            }
            set
            {
                
                _messenger.SendMessage(OnStepModeIsCalled, $"ACNCAStepMode, {Convert.ToInt32(value)}");
                do
                {
                    System.Threading.Thread.Sleep(100);
                } while (_stepMode != value); 
            }
        }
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

        #region Push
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
            
            StringBuilder strSegments= new StringBuilder();
            foreach (CNCASegment segment in segments)
            {
                strSegments.Append( $"ACNCAPushType,{segment.EncriptedType};");
                foreach (int parameter in segment.Parameters)
                {
                    strSegments.Append($"ACNCAPushParam,{parameter};");
                }
            }
            _messenger.SendMessage(OnPushSegmentsIsCalled,strSegments.ToString(), MessageType.BulkMessage);
        }
        #endregion
        #region CallBacks
        private void OnCNCACLearIsCalled(object arg1, AACommEventArgs arg2)
        {
            if (!arg2.IsError)
            {
                
            }
        }
        private void OnStepModeIsCalled(object arg1, AACommEventArgs arg2)
        {
            if (!arg2.IsError)
            {
                _stepMode = Convert.ToBoolean(Convert.ToInt32(arg2.MsgSent.Substring(15)));
            }
        }
        private void OnFreeSpaceIsCalled(object arg1, AACommEventArgs arg2)
        {
            if (!arg2.IsError)
            {
                FreeSpace = Convert.ToInt32(arg2.MsgReceived);
                
                CalculateFreeSpace();
            }

        }
        private void OnPushSegmentsIsCalled(object arg1, AACommEventArgs arg2)
        {
            Sending = false;
            if (!arg2.IsError) {
                
            }
        }
        #endregion
    }
}
