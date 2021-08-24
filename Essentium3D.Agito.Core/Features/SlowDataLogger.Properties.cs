using Essentium3D.Agito.Domain;
using System;

namespace Essentium3D.Agito.Core.Features
{
    public partial class SlowDataLogger
    {
        #region Constants
        public const double PERIOD_IN_SECONDS = 16.0 / 16384.0;  // A logging cycle is 16 interrup samples, 1 interrupt is 16.384 kHz
        #endregion
        /// <summary>
        /// 
        /// </summary>
        private readonly Messenger _messenger;

        /// <summary>
        /// Timer that controls the request rate for Upload.
        /// </summary>
        private System.Timers.Timer UploadTimer;

        /// <summary>
        /// Sets the Upload refresh period of the timer task
        /// </summary>
        public int UploadRefreshPeriod { get; set; } = 500;

        

        /// <summary>
        /// Gap between packets, number of ‘periods’ to count between data collection points, where each ‘period’ is equal exactly to 16 samples
        /// 16 samples is 16/16384 [seconds] = 0.0009765625 [sec] = 0.9765.. [msec]
        ///  Range: 10 - 1000000
        /// </summary>
        public int Gap
        {
            get => _messenger.GetParameter<int>($"LoggerGap");
            set => _messenger.SetParameter<int>($"LoggerGap", value);
        }

        /// <summary>
        /// Specifies the log file name to dump data.
        /// Default is Environment.CurrentDirectory + "\\Logfile.txt"
        /// </summary>
        public string LogFileName { get; set; } = Environment.CurrentDirectory + "\\Logfile.csv";

        /// <summary>
        /// 0: FULL_PAUSE Logger halts(paused) when the Logger FIFO is too full.
        /// 1: OVERWRITE_OLD Logger overwrites old packets.
        /// </summary>
        public LoggerMode LogMode
        {
            get
            {
                return (LoggerMode)_messenger.GetParameter<int>($"LoggerFullMod");
            }
            set
            {
                _messenger.SetParameter<int>($"LoggerFullMod", (int)value);
            }
        }

        /// <summary>
        /// Packet size (in number of (long) items)
        /// </summary>
        public int PackageSize => _messenger.GetParameter<int>("LoggerStatus[1]");

        /// <summary>
        /// Free space in the logger FIFO (in number of (long) items). Note: not number of packets.
        /// </summary>
        public int FreeSpace => _messenger.GetParameter<int>("LoggerStatus[2]");

        /// <summary>
        /// Logger State:
        ///     0 – Not logging.
        ///     1 – Logging.
        ///     2 – Temporary paused due to not enough space to push next packet.
        /// </summary>
        public LoggerState State => (LoggerState)_messenger.GetParameter<int>($"LoggerStatus[3]");

        /// <summary>
        /// The ID of the packet that was last logged (or is in the middle of being logged now (group 1 was already logged)
        /// </summary>
        public int LastLoggedID => _messenger.GetParameter<int>($"LoggerStatus[4]");

        /// <summary>
        /// Number of packets that were lost (overwritten or skipped, depending on LoggerFullMod)
        /// </summary>
        public int LostPackages => _messenger.GetParameter<int>($"LoggerStatus[5]");
    }   
}
