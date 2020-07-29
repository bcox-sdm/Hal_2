using Essentium3D.Agito.Domain.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace Essentium3D.Agito.Core
{
    public partial class SlowDataLogger
    {

        // Specify what you want to happen when the Elapsed event is raised.
        private void OnUploadTimedEvent(object source, ElapsedEventArgs e)
        {
            while(FreeSpace < 8192)
            {
                Logger.WriteLine(this.Upload());
            }
            
        }
    }
}
