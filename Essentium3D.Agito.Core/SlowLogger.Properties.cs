using AAComm;
using AAComm.Services;
using Essentium3D.Agito.Core.Keywords;
using Essentium3D.Agito.Domain;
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
        private Messenger _messenger;

        /// <summary>
        /// Returns true if Slow Logger is enabled
        /// </summary>
        public bool IsEnabled => _messenger.GetParameter<bool>($"LoggerOn");

        /// <summary>
        /// Gap between packets, in msec.
        ///  Range: 10 - 1000000
        /// </summary>
        public int Gap
        {
            get
            {
                return _messenger.GetParameter<int>($"LoggerGap");
            }
            set
            {
                _messenger.SetParameter<int>($"LoggerGap", value);
            }
        }

        /// <summary>
        /// 0: Logger halts(paused) when the Logger FIFO is too full.
        /// 1: Logger overwrites old packets.
        /// </summary>
        public LoggerMode LogMode
        {
            get
            {
                return (LoggerMode)_messenger.GetParameter<int>($"LoggerFullMode");
            }
            set
            {
                _messenger.SetParameter<int>($"LoggerFullMode", (int)value);
            }
        }
    }
}
