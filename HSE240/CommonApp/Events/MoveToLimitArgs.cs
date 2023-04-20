using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public class MoveToLimitArgs : BaseArgs, IDescribe
    {
        public bool MoveToForwardLimit;
        public bool Done;

        public MoveToLimitArgs(bool moveToForwardLimit, bool Done = false)
        {
            this.MoveToForwardLimit = moveToForwardLimit;
            this.Done = Done;
        }

        public string Describe(string Preface = "")
        {
            return Preface + "MoveToForwardLimit: " + MoveToForwardLimit + ", Done: " + Done;
        }
    }
}
