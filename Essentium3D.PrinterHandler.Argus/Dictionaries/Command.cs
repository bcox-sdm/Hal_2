using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Argus.Dictionaries
{
    public class Command
    {
        public string CommandString { get; set; }

        public int Order { get; set; }

        public string Description { get; set; }

        public Action<List<string>> Process { get; set; }
    }
}
