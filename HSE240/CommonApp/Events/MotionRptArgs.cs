using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public class MotionRptArgs : BaseArgs, IDescribe
    {
        public double Position;
        public bool IsMoving;
        public bool IsFaulted;

        public MotionRptArgs(double Position, bool IsMoving, bool IsFaulted)
        {
            this.Position = Position;
            this.IsMoving = IsMoving;
            this.IsFaulted = IsFaulted;
        }

        public virtual string Describe(string Preface = "")
        {
            return Preface + " Position: " + Position + ", IsMoving:" + IsMoving + ", IsFaulted:" + IsFaulted;
        }
    }
}
