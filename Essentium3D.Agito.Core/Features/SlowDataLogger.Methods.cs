using AAComm.Services;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.ErrorHandler;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Essentium3D.Agito.Core.Features
{
    public partial class SlowDataLogger
    {

        #region Private fields

        private int _numberOfVariables;
        private double _timeStamp;
        private double _timeGap;
        private bool _useNewVariableLogger;

        #endregion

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
        /// 1) Create log header
        /// 2) Clear all history
        /// 3) Use definitions of LoggerGap and LogggerParams[] as they are now
        /// 4) Clear statuses
        /// 5) Start logging.
        /// Also copy into LoggerAbout all the logging definitions as being used for this logging session.
        /// </summary>
        public void Restart(LoggerHeader customHeader = null)
        {
            // Start and Stop quickly to get valid data from GetAbout
            Enable();
            Disable();

            _timeGap = GetAbout()[0];
            _useNewVariableLogger = _timeGap == -1;

            if (_useNewVariableLogger)
            {
                // Get last session data
                double gap = Gap * 0.001;
                double samples = Math.Floor(gap / PERIOD_IN_SECONDS);
                _timeGap = samples * PERIOD_IN_SECONDS;
            }
            else
            {
                _timeGap = _timeGap * PERIOD_IN_SECONDS;
            }

            int[] data = GetAbout().Skip(3).ToArray(); // skip extra info
            CanDescriptionBuilder cdb = new CanDescriptionBuilder(); // use this to parse the can messages

            // Create Default Column Names
            List<string> headerColumns = new List<string>(); // new header
            headerColumns.Add("TimeStamp,id");
            _numberOfVariables = 0;
            foreach (int code in data)
            {
                if (code != 0)
                {
                    headerColumns.Add(cdb.GetParameterFromCanDescription(code, _messenger.CommAPI.MessagesContainer));
                    _numberOfVariables++;
                }
            }

            // Create Default Header 
            if (customHeader == null)
            {
                customHeader = new LoggerHeader
                {
                    ColumnNames = headerColumns,
                    Description = $"Controller IP Address: {_messenger.IpAddress}",
                    FileName = LogFileName,
                    MachineID = "000"
                };
            }

            customHeader.TimeGap = _timeGap;

            Disable();
            using (StreamWriter w = File.CreateText($"{LogFilePath}{LogFileName}"))
            {
                w.Write(customHeader.ToString());
            }
            _timeStamp = 0;
            Enable();
        }

        /// <summary>
        /// Starts pulling AllStat data
        /// </summary>
        public void StartUploadTimer(LoggerHeader customHeader = null)
        {
            Restart(customHeader); //Starts the logger on the controller
            UploadTimer.Interval = UploadRefreshPeriod;
            UploadTimer.Start(); //Starts the uploader event
        }

        /// <summary>
        /// Stop requesting Upload Data
        /// </summary>
        public void StopUploadTimer()
        {
            Disable(); //Stops the data logger on the controller
            UploadTimer.Stop(); //Stops the uploader event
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
                ConfigureLogDataEntry(activeAxis[i - 1], "PosRef", false, 0, group: i, entryNum: 1);
                ConfigureLogDataEntry(activeAxis[i - 1], "Pos", false, 0, group: i, entryNum: 2);
                ConfigureLogDataEntry(activeAxis[i - 1], "dPosRef", false, 0, group: i, entryNum: 3);
                ConfigureLogDataEntry(activeAxis[i - 1], "Vel", true, 3, group: i, entryNum: 4);
                ConfigureLogDataEntry(activeAxis[i - 1], "MotorCurr", false, 0, group: i, entryNum: 5);
            }
        }

        /// <summary>
        /// Loads a canCode to the a specific group and entry number
        /// </summary>
        /// <param name="port"></param>
        /// <param name="mnemonic"></param>
        /// <param name="isArray"></param>
        /// <param name="index"></param>
        /// <param name="group"></param>
        /// <param name="entryNum"></param>
        public void ConfigureLogDataEntry(Port port, string mnemonic, bool isArray, int index, int group, int entryNum)
        {
            CanDescriptionBuilder canDescriptionBuilder = new CanDescriptionBuilder();
            MessageData infoData = _messenger.CommAPI.MessagesContainer.GetDataFromMnemonic(mnemonic);
            int complexCanCode = canDescriptionBuilder.GetCanDescription($"{port.PortIdChar}", infoData.CANCode, isArray, index);
            if (group > 8 | group < 1)
                throw new AgitoException(AgitoWrapperErrorCodes.GROUP_NOT_VALID, $"Access invalid to group: {group}");
            if (entryNum > 5 | entryNum < 1)
                throw new AgitoException(AgitoWrapperErrorCodes.GROUP_ENTRY_NOT_VALID, $"Access invalid to group entry: {entryNum}");
            int paramsIndex = (group - 1) * 5 + entryNum;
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
            int[] aboutData = new int[43];
            try
            {
                for (int i = 1; i <= 43; i++)
                {
                    aboutData[i - 1] = _messenger.GetParameter<int>($"LoggerAbout[{i}]");
                }
            }
            catch (Exception)
            {
                throw new AgitoException(AgitoWrapperErrorCodes.UNKNOWN, "Error on LoggerAbout");
            }

            return aboutData;
        }
    }
}
