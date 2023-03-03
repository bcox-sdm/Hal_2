using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public class JobReadyArgs : BaseArgs, IDescribe
    {
        public string JobId;
        public string Filename;
        public string Error;            // Blank if no error

        public JobReadyArgs(string JobId, string Filename, string Error = "")
        {
            this.JobId = JobId;
            this.Filename = Filename;
            this.Error = Error;
        }

        public JobReadyArgs(String2Args Args, string Error = "")
        {
            this.JobId = Args.s;
            this.Filename = Args.s2;
            this.Error = Error;
        }

        public string Describe(string Preface = "")
        {
            return Preface + "JobReadyArgs: FileName = " + Filename + ", " + Error;
        }
    }
}
