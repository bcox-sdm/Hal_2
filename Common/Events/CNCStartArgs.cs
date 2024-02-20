using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Events
{
    public class CNCStartArgs : BaseArgs
    {
        public object PrintInfo;                                    // Note: for all present machines, this is a GcodeSegmentStreamerBase, but we don't want to limit Common to that type.
                                                                    // The subscribing controller should validate this to be whatever is required to start the CNC print on that particular controller.
                                                                    // For some controllers, this will be simply a string representing the filename of the file to print.
        public CNCStartArgs(object printInfo)
        {
            PrintInfo = printInfo;
        }

        public override string Describe(string preface = "") { return $"{preface}CNCStartArgs"; }
    }
}
