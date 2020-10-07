using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Core.Features
{
    /// <summary>
    /// Slow logger class controls the data logger of Agito Controllers and provides properties to configure and methods to start and collect data
    /// </summary>
    public partial class SlowDataLogger
    {
        /// <summary>
        /// Ctor of SlowLogger
        /// </summary>
        /// <param name="messenger"></param>
        public SlowDataLogger(Messenger messenger)
        {
            _messenger = messenger;
            UploadTimer = new System.Timers.Timer();
            UploadTimer.Elapsed -= new System.Timers.ElapsedEventHandler(OnUploadTimedEvent);
            UploadTimer.Elapsed += new System.Timers.ElapsedEventHandler(OnUploadTimedEvent);
        }
    }
}
