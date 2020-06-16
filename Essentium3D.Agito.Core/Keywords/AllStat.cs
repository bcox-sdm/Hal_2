using AAComm.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Core.Keywords
{
    internal class AllStat : MessageData
    {
        public const string KeyWord = "ALLSTAT";
        public uint value { get; set; }
    }
}
