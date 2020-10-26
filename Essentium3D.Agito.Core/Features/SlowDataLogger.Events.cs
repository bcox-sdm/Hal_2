using Essentium3D.Agito.Domain.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace Essentium3D.Agito.Core.Features
{
    public partial class SlowDataLogger
    {
        private readonly object lockMe = new object();

        public string LogFilePath { get; set; } = "";

        // Specify what you want to happen when the Elapsed event is raised.
        private void OnUploadTimedEvent(object source, ElapsedEventArgs e)
        {
            lock(lockMe)
            {
                using (StreamWriter w = File.AppendText($"{this.LogFilePath}{this.LogFileName}"))
                {
                    w.WriteLine(this.Upload());
                }
            }
            
        }
    }
}
