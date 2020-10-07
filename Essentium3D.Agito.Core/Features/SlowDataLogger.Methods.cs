using AAComm.Services;
using Essentium3D.Agito.Domain.Keywords;
using Essentium3D.Agito.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Core;

namespace Essentium3D.Agito.Core.Features
{
    public partial class SlowDataLogger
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
        /// Starts pulling AllStat data
        /// </summary>
        public void StartUploadTimer()
        {
            this.Restart(); //Starts the logger on the controller
            this.UploadTimer.Interval = this.UploadRefreshPeriod;
            this.UploadTimer.Start(); //Starts the uploader event
        }

        /// <summary>
        /// Stop requesting Upload Data
        /// </summary>
        public void StopUploadTimer()
        {
            this.Disable(); //Stops the data logger on the controller
            this.UploadTimer.Stop(); //Stops the uploader event
        }

        /// <summary>
        /// Use this function to automatically configure the Logger.
        /// Each axis will be assigned one group.
        /// The following parameters are going to be selected for upload
        /// PosRef, Pos, PosDRef, Vel[3], MotorCurr
        /// </summary>
        /// <param name="activeAxis"></param>
        public void ConfigureLoggerDefault(List<Axis> activeAxis)
        {
            for (int i = 1; i <= activeAxis.Count; i++)
            {
                this.ConfigureLogDataEntry(activeAxis[i - 1], "PosRef", false, 0, group: i, entryNum: 1);
                this.ConfigureLogDataEntry(activeAxis[i - 1], "Pos", false, 0, group: i, entryNum: 2);
                this.ConfigureLogDataEntry(activeAxis[i - 1], "dPosRef", false, 0, group: i, entryNum: 3);
                this.ConfigureLogDataEntry(activeAxis[i - 1], "Vel", true, 3, group: i, entryNum: 4);
                this.ConfigureLogDataEntry(activeAxis[i - 1], "MotorCurr", false, 0, group: i, entryNum: 5);
            }
        }


        /// <summary>
        /// Loads a canCode to the a specific group and entry number
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="mnemonic"></param>
        /// <param name="isArray"></param>
        /// <param name="index"></param>
        /// <param name="group"></param>
        /// <param name="entryNum"></param> 
        private void ConfigureLogDataEntry(Axis axis, string mnemonic, bool isArray, int index, int group, int entryNum)
        {
            CanDescriptionBuilder canDescriptionBuilder = new CanDescriptionBuilder();
            MessageData infoData = _messenger.CommAPI.MessagesContainer.GetDataFromMnemonic(mnemonic);
            int complexCanCode = canDescriptionBuilder.GetCanDescription($"{axis.PortIdChar}", infoData.CANCode, isArray, index);
            if (group > 8 | group < 1)
                throw new AgitoException(AgitoWrapperErrorCodes.GROUP_NOT_VALID, $"Access invalid to group: {group}");
            if (entryNum > 5 | entryNum < 1)
                throw new AgitoException(AgitoWrapperErrorCodes.GROUP_ENTRY_NOT_VALID, $"Access invalid to group entry: {entryNum}");
            int paramsIndex = (group - 1)*5 + entryNum;
            _messenger.SetParameter<int>($"LoggerParams[{paramsIndex}]", complexCanCode);
        }

        /// <summary>
        /// Supported, as any keyword, over all communication channels.
        /// Responds with the data of the logged packets, but not more than 200 items(numbers) from the packets.How many packets it is? Depends on the packet size.
        /// Responds with full packets only.
        /// First number in the list is the number of packets included in the reply.
        /// This number is followed by the packets (each packet includes its ID, followed by the items of the packet).
        /// Comma separation between the items.
        /// At the end of this list, an additional dummy 0 value is sent, followed by the ">" to indicate end of reply.
        /// </summary>
        /// <returns></returns>
        public string Upload()
        {
            if (_messenger.IsConnected)
            {
                AACommEventArgs response = _messenger.SendMessage(new AACommMessage("ALoggerUpload"));
                if (response.IsError)
                    throw new AgitoException(AgitoWrapperErrorCodes.MESSAGE_ERROR, $"{response.MsgReceived}");
                return response.MsgReceived;
            }
            return "Not Connected";
        }

        /// <summary>
        /// Holds the definitions that are being used for the active (or last) logger session.
        /// LoggerAbout[1]:           The used LoggerGap.Value of 0 in case no logging was done after power on.
        /// LoggerAbout[2]:           The used LoggerFullMod.
        /// LoggerAbout[3]:           The value of the controller's Time parameter when the logger was started.
        /// LoggerAbout[4 - 43]:     Copy of LoggerParams[] that was/is being used for the last/active logger session.
        /// </summary>
        public int[] GetAbout()
        {
            var response = _messenger.SendMessage(new AACommMessage("ALoggerAbout[*]"));
            if (response.IsError)
                throw new AgitoException(AgitoWrapperErrorCodes.UNKNOWN, "Error on test fr LoggerAbout[*]");
            string[] dataArray = response.MsgReceived.Split(',');
            int length = dataArray.Length;
            int[] aboutData = new int[length];
            for (int i = 0; i < length; i++)
            {
                bool parseOk = int.TryParse(dataArray[i], out aboutData[i]);
                if (!parseOk)
                    throw new AgitoException(AgitoWrapperErrorCodes.LOGGER_ABOUT_PARSE_ERROR, $"Error in parsiong {dataArray[i]}");
            }
            return aboutData;
        }




    }
}
