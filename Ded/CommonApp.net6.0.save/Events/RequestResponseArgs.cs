using Common.Events;

namespace CommonApp.Events
{
    public class RequestResponseArgs : BaseArgs
    {
        public EventIDs RequestId;
        private string Error;

        public RequestResponseArgs(EventIDs RequestId, string Error="")
        {
            this.RequestId = RequestId;
            this.Error = Error;
        }

        public override string Describe(string Preface = "")
        {
            return Preface + " RequestId: " + RequestId + ", Error: " + Error;
        }
    }
}
