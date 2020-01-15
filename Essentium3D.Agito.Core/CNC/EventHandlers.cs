using AAComm.Services;
using AAComm.Shared;
using Essentium3d.Agito.Segments;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Messaging;

namespace Essentium3D.Agito.Core
{
    public partial class CNC
    {
       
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
            if (!arg2.IsError)
            {

            }
        }
    }
}
