using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Common.GatedEvents;

namespace CommonApp
{
    public class JobFileReadyArgs : EventArgs, IDescribe
    {
        public string JobId;
        public string Filename;
        public string Error;            // Blank if no error

        public JobFileReadyArgs(string JobId, string Filename, string Error = "")
        {
            this.JobId = JobId;
            this.Filename = Filename;
            this.Error = Error;
        }

        public JobFileReadyArgs(String2Args Args, string Error = "")
        {
            this.JobId = Args.s;
            this.Filename = Args.s2;
            this.Error = Error;
        }

        public string Describe(string Preface = "")
        {
            return Preface + "JobFileReadyArgs: FileName = " + Filename + ", " + Error;
        }
    }
}
