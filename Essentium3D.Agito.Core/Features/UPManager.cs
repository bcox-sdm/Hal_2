using Essentium3D.Agito.Domain;
using Essentium3D.Agito.ErrorHandler;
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

        internal ThreadState ProgStat_1 => (ThreadState)_messenger.GetParameter<int>($"ProgStat[1]");
        internal ThreadState ProgStat_2 => (ThreadState)_messenger.GetParameter<int>($"ProgStat[2]");
        internal ThreadState ProgStat_3 => (ThreadState)_messenger.GetParameter<int>($"ProgStat[3]");
        internal ThreadState ProgStat_4 => (ThreadState)_messenger.GetParameter<int>($"ProgStat[4]");
        internal ThreadState ProgStat_5 => (ThreadState)_messenger.GetParameter<int>($"ProgStat[5]");
        internal ThreadState ProgStat_6 => (ThreadState)_messenger.GetParameter<int>($"ProgStat[6]");
        internal ThreadState ProgStat_7 => (ThreadState)_messenger.GetParameter<int>($"ProgStat[7]");
        internal ThreadState ProgStat_8 => (ThreadState)_messenger.GetParameter<int>($"ProgStat[8]");
        /// <summary>
        /// Return an array with all the User Program Status
        /// </summary>
        public ThreadState[] ProgStat => new ThreadState[] { ProgStat_1, ProgStat_2, ProgStat_3, ProgStat_4, ProgStat_5, ProgStat_6, ProgStat_7, ProgStat_8 };


        internal AgitoErrors ProgError_1 => (AgitoErrors)_messenger.GetParameter<int>($"ProgError[1]");
        internal AgitoErrors ProgError_2 => (AgitoErrors)_messenger.GetParameter<int>($"ProgError[2]");
        internal AgitoErrors ProgError_3 => (AgitoErrors)_messenger.GetParameter<int>($"ProgError[3]");
        internal AgitoErrors ProgError_4 => (AgitoErrors)_messenger.GetParameter<int>($"ProgError[4]");
        internal AgitoErrors ProgError_5 => (AgitoErrors)_messenger.GetParameter<int>($"ProgError[5]");
        internal AgitoErrors ProgError_6 => (AgitoErrors)_messenger.GetParameter<int>($"ProgError[6]");
        internal AgitoErrors ProgError_7 => (AgitoErrors)_messenger.GetParameter<int>($"ProgError[7]");
        internal AgitoErrors ProgError_8 => (AgitoErrors)_messenger.GetParameter<int>($"ProgError[8]");
        /// <summary>
        /// Return an array with all the User Program Errors
        /// </summary>
        public AgitoErrors[] ProgError => new AgitoErrors[] { ProgError_1, ProgError_2, ProgError_3, ProgError_4, ProgError_5, ProgError_6, ProgError_7, ProgError_8 };

        /// <summary>
        /// Returns the program information
        /// </summary>
        public string ProgInfo {
            get
            {
                var response = _messenger.SendMessage(new AAComm.Services.AACommMessage("AProgInfo"));
                if (!response.IsError)
                {
                    return response.MsgReceived;
                }
                else
                    throw new AgitoException(AgitoWrapperErrorCodes.SEND_MESSAGE_ERROR, "ProgInfo Error");
            }
        }


        /// <summary>
        /// Constructor to initialize UPManager
        /// </summary>
        /// <param name="messenger"></param>
        public UPManager(Messenger messenger)
        {
            _messenger = messenger;
        }

        #region Methods

        public Version GetVersion()
        {
            try
            {
                var _currentUsuerProgramVersion = ProgInfo;

                var currentVersion = default(Version);

                var parseSuccesful = Version.TryParse(_currentUsuerProgramVersion.Split('\r')[8], out currentVersion);

                if (!parseSuccesful)
                {
                    currentVersion = new Version("0.0.0.0");
                }

                return currentVersion;

            }catch
            {
                return new Version("0.0.0.0");
            }

        }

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
