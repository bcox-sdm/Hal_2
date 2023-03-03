using Common.Events;
using Common.GatedEvents;
using Essentium3D.Hse240.API.Events;

namespace CommonApp
{
    public class RequestResponseArgs : BaseArgs, IDescribe
    {
        public MessageIds RequestId;
        private string Error;

        public RequestResponseArgs(MessageIds RequestId, string Error="")
        {
            this.RequestId = RequestId;
            this.Error = Error;
        }

        public string Describe(string Preface = "")
        {
            return Preface + " RequestId: " + RequestId + ", Error: " + Error;
        }
    }
}
