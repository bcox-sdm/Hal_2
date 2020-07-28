using Essentium3D.Agito.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Core
{
    public partial class SlowLogger
    {
        /// <summary>
        /// Starts the Logging Process:
        /// 1) Clear all history
        /// 2) Use definitions of LoggerGap and LogggerParams[] as they are now
        /// 3) Clear statuses 
        /// 4) Start logging.
        /// Also copy into LoggerAbout all the logging definitions as being used for this logging session.
        /// </summary>
        public void Enable()
        {
            _messenger.SetParameter<bool>($"LoggerOn", true);
        }

        /// <summary>
        /// Stop logging. Old logged data is kept and can be uploaded (Logger.Upload()).
        /// </summary>
        public void Disable()
        {
            _messenger.SetParameter<bool>($"LoggerOn", false);
        }

        /// <summary>
        /// Restarts the Logging Process:
        /// 1) Clear all history
        /// 2) Use definitions of LoggerGap and LogggerParams[] as they are now
        /// 3) Clear statuses 
        /// 4) Start logging.
        /// Also copy into LoggerAbout all the logging definitions as being used for this logging session.
        /// </summary>
        public void Restart()
        {
            this.Disable();
            this.Enable();
        }

        /// <summary>
        /// Loads a canCode to the a specific group and entry number
        /// </summary>
        /// <param name="canCode"></param>
        /// <param name="group"></param>
        /// <param name="entryNum"></param> 
        public void ConfigureLogDataEntry(int canCode, int group, int entryNum)
        {
            if (group > 8 | group < 1)
                throw new AgitoException(AgitoWrapperErrorCodes.GROUP_NOT_VALID, $"Access invalid to group: {group}");
            if (entryNum > 5 | entryNum < 1)
                throw new AgitoException(AgitoWrapperErrorCodes.GROUP_ENTRY_NOT_VALID, $"Access invalid to group entry: {entryNum}");
            int index = (group - 1)*5 + entryNum;
            _messenger.SetParameter<int>($"LoggerParams[{index}]", canCode);
        }




    }
}
