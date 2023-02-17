using Essentium3D.DesktopApps.Domain;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.TestHMI.Models
{
    /// <summary>
    /// Model used to map files for the File Handler
    /// NOTE: this is also used for 2-way binding
    /// </summary>
    public class FileModel : ViewModelBase
    {
        private bool _enableOptimization;

        public string Name { get; set; }
        public string VolumeLabel { get; set; }
        public DateTime Date { get; set; }
        public string Size { get; set; }
        public string Path { get; set; } // AA - Used only in the Orchestrator Client

        public FileInfo File { get; set; }
   
    }
}
