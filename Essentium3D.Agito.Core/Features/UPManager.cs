using Essentium3D.Agito.Domain;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Core.Features
{
    /// <summary>
    /// This class manages the user programs of the Agito Controller
    /// </summary>
    public class UPManager
    {
        private Messenger _messenger;

        /// <summary>
        /// Constructor to initialize UPManager
        /// </summary>
        /// <param name="messenger"></param>
        public UPManager(Messenger messenger)
        {
            _messenger = messenger;
        }

        #region Methods

        /// <summary>
        /// Halt the execution of all threads
        /// </summary>
        public void HaltAll()
        {
            _messenger.SendCommand("ProgHaltAll");
        }

        /// <summary>
        /// Reset the execution of all threads
        /// </summary>
        public void ResetAll()
        {
            _messenger.SendCommand("ProgResetAll");

        }


        /// <summary>
        /// Run the required task as the required thread number
        /// </summary>
        public void RunTask(int ThreadNum, int taskNum)
        {
            _messenger.SetParameter<int>($"ProgRun[{ThreadNum}]", taskNum);

        }

        /// <summary>
        /// Run Main Task (Task 1 on Thread 1)
        /// </summary>
        public void RunMainTask()
        {
            RunTask(1, 1);
        }

        /// <summary>
        /// Routine to reset UserPrograms
        /// </summary>
        public void ResetUserPrograms()
        {
            HaltAll();
            ResetAll();
            RunMainTask();
        }
        #endregion
    }
}
